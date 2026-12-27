// The asteroids: gray rock, its facets half drawn and half real. All of them share this shader, each color of rock is a
// material.
//
// The mesh brings:
//   normal  the direction of the smooth rock. The facets come out of the shape itself, the smooth rock softens them
//   uv      where on the rock a point is, in units, there the shader looks up its noise
//   color   how much light gets there in r, less in the dents. The dark floor of the dents and stains in g, worn edges
//           in b, a random number in a
// The noise has billows in r, flames in g, scratches in b and slow clouds in a.
Shader "ANIMO/Asteroid"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise per Unit", Range(0.05, 2)) = 0.4

        [Header(Rock)]
        _Stone ("Stone", Color) = (0.36, 0.36, 0.36, 1)
        _Dust ("Lighter Patches", Color) = (0.427, 0.427, 0.427, 1)
        _Dark ("In the Dents", Color) = (0.278, 0.278, 0.278, 1)
        _Edge ("Worn Edges", Color) = (0.616, 0.616, 0.616, 1)
        _Patches ("Patches", Range(0, 1)) = 0.5
        _Crumbly ("Crumbly Border of the Dents", Range(0, 1)) = 0.3
        _Worn ("Worn Edges", Range(0, 1)) = 0.4
        _Grain ("Grain", Range(0, 1)) = 0.15

        [Header(Shape)]
        _Facets ("Facets", Range(0, 2)) = 1.35
        _Tones ("Shades of the Facets", Range(0, 1)) = 0.28
        _Bumps ("Bumps", Range(0, 0.1)) = 0.013

        [Header(Light)]
        _Contrast ("Contrast", Range(0, 1)) = 0.9
        _Shadow ("Light in the Shadow", Range(0, 1)) = 0.35
        _FillLight ("From all Sides", Color) = (0.11, 0.133, 0.188, 1)
        _RimLight ("Along the Outline", Color) = (0.3, 0.36, 0.46, 1)

        [Header(World)]
        _Curvature ("Curvature", Float) = 0.001
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            // Before the rest, all asteroids in a row. In between, Unity would switch the shader for every asteroid.
            "Queue" = "Geometry-1"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Space.hlsl"

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _Stone;
                half4 _Dust;
                half4 _Dark;
                half4 _Edge;
                half4 _FillLight;
                half4 _RimLight;
                float _NoiseScale;
                half  _Crumbly;
                half  _Patches;
                half  _Worn;
                half  _Grain;
                half  _Contrast;
                half  _Shadow;
                half  _Facets;
                half  _Tones;
                float _Bumps;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 place      : TEXCOORD0;
                half4  color      : COLOR;
            };

            // With anti-aliasing a triangle also colors pixels whose middle lies beside it. centroid keeps a value
            // inside the triangle there. Otherwise it runs past the corners, and edges get too bright or dark dots.
            struct Varyings
            {
                float4 positionCS         : SV_POSITION;
                float3 fromCamera         : TEXCOORD0; // the position, small numbers even at the end of the world
                centroid half3 normalWS   : TEXCOORD1;
                float2 place              : TEXCOORD2; // where on the rock
                centroid half3 rock       : TEXCOORD3; // light, dark, worn
                nointerpolation half tone : TEXCOORD4;
                centroid half4 haze       : TEXCOORD5;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;

                // Bends with the world, see BendWorld.shader.
                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float  depth      = positionWS.z - _WorldSpaceCameraPos.z;
                float  beside     = length(positionWS.xy);
                positionWS.y     -= depth * depth * _Curvature;

                output.positionCS = TransformWorldToHClip(positionWS);
                output.fromCamera = positionWS - _WorldSpaceCameraPos;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.place      = input.place * _NoiseScale;
                output.haze       = GetHaze(output.fromCamera, beside);
                output.rock       = input.color.rgb;
                output.tone       = input.color.a - 0.5;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place);
                half4 fine  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place * 3.7 + 0.37);
                half  light = input.rock.x;

                // The facets. Which way the derivatives point depends on the graphics API, but what is visible looks
                // to the camera. Far away the facets are only a few pixels large and would flicker, there the smooth
                // rock stays.
                half3  view       = SafeNormalize(-input.fromCamera);
                half3  smoothRock = normalize(input.normalWS);
                float3 across     = ddx(input.fromCamera);
                float3 up         = ddy(input.fromCamera);
                float  pixel      = length(across);
                across           /= pixel;
                up               /= pixel;
                half   near       = saturate(1.4 - 9.0 * pixel);
                half3  flatNormal = normalize(cross(up, across));
                flatNormal        = dot(flatNormal, view) < 0.0 ? -flatNormal : flatNormal;
                half3  normal     = normalize(lerp(smoothRock, flatNormal, _Facets * near));

                // Bumps out of the noise: how fast the height changes along the surface tilts the normal.
                float  height = (noise.r + 0.35 * fine.r) * _Bumps / pixel;
                half3  sideX  = cross(up, normal);
                half3  sideY  = cross(normal, across);
                half   area   = dot(across, sideX);
                half3  slope  = sign(area) * (ddx(height) * sideX + ddy(height) * sideY);
                normal        = normalize(abs(area) * normal - slope);

                // Seen exactly from the side a facet has no direction, and all this is not a number.
                normal        = IsFinite(dot(normal, normal)) ? normal : smoothRock;

                // Darker rock on the floor of the dents, with a crumbly border, lighter patches elsewhere, worn edges.
                half  clouds = noise.a + 0.35 * (fine.a - 0.56);
                half  dark   = smoothstep(0.3, 0.7, input.rock.y + (0.56 - clouds) * _Crumbly);
                half  dust   = smoothstep(0.58, 0.64, clouds + 0.12 * fine.r) * _Patches;
                half  worn   = saturate(input.rock.z * 1.4 + noise.r - 1.0) * _Worn;
                half3 albedo = lerp(_Stone.rgb, _Dust.rgb, dust);
                albedo       = lerp(albedo, _Dark.rgb, dark);
                albedo       = lerp(albedo, _Edge.rgb, worn);
                albedo      *= 1.0 + (fine.r - 0.63 + 0.5 * (noise.r - 0.63)) * _Grain + input.tone * _Tones;

                Light mainLight = GetMainLight();
                half  sun       = saturate(dot(normal, mainLight.direction));
                sun            *= lerp(1.0, 0.3 + sun, _Contrast) * (0.4 + 0.6 * light);
                half  outline   = 1.0 - saturate(dot(normal, view));
                half3 fill      = (SampleSH(normal) * _Shadow + _FillLight.rgb) * light;
                half3 rim       = _RimLight.rgb * (outline * outline * outline * light * 0.5);
                half3 color     = albedo * (mainLight.color * sun + fill) + rim;
                return half4(color * (1.0 - input.haze.a) + input.haze.rgb, 1.0);
            }
            ENDHLSL
        }
    }
}
