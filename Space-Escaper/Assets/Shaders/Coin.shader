// The coins on the track: nuts out of gold with some rust. There is nothing around them in space that metal could
// mirror, so the gold looks up what it mirrors in a matcap, the picture of a gold ball in a studio. That makes it glint
// as the coin turns.
//
// The mesh brings:
//   uv     the unfolded metal in repeats of the noise, exactly one around the thread
//   uv2    where on its side a point is: 0 and 1 are the edges of the side, there the metal is worn
//   color  how much light gets there in r. Where it is dark, in the thread, more rust gathers
// The noise has billows in r, flames in g, scratches in b and slow clouds in a.
Shader "ANIMO/Coin"
{
    Properties
    {
        [NoScaleOffset] _Matcap ("Matcap of the Gold", 2D) = "gray" {}
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        [IntRange] _FineScale ("Finer Noise", Range(1, 8)) = 5

        [Header(Gold)]
        _Gold ("Tint", Color) = (1, 0.925, 0.81, 1)
        _GoldInside ("Tint where it is dark", Color) = (0.765, 0.505, 0.215, 1)
        _Bulge ("Bulge of the flat Sides", Range(0, 1)) = 0.8
        _Dents ("Dents", Range(0, 1)) = 0.1
        _Scratches ("Scratches", Range(0, 1)) = 0.2
        _Worn ("Worn Edges", Range(0, 1)) = 0.5
        _WornGold ("Gold on the worn Edges", Color) = (1, 0.8, 0.42, 1)

        [Header(Rust)]
        _Rust ("Amount", Range(0, 1)) = 0.48
        _RustInside ("More of it where it is dark", Range(0, 2)) = 0.6
        _RustDark ("Dark Rust", Color) = (0.355, 0.165, 0.08, 1)
        _RustLight ("Light Rust", Color) = (0.71, 0.385, 0.165, 1)
        _Stain ("Stained Gold around it", Color) = (0.815, 0.565, 0.315, 1)
        _Grain ("Grain", Range(0, 2)) = 1

        [Header(Light)]
        _FillLight ("On the Rust from all Sides", Color) = (0.45, 0.42, 0.4, 1)

        [Header(World)]
        _Curvature ("Curvature", Float) = 0.001
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            // After the asteroids, all coins in a row. In between, Unity would switch the shader for every coin.
            "Queue" = "Geometry+1"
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

            TEXTURE2D(_Matcap);
            SAMPLER(sampler_Matcap);
            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _Gold;
                half4 _GoldInside;
                half4 _WornGold;
                half4 _RustDark;
                half4 _RustLight;
                half4 _Stain;
                half4 _FillLight;
                half  _FineScale;
                half  _Bulge;
                half  _Dents;
                half  _Scratches;
                half  _Worn;
                half  _Rust;
                half  _RustInside;
                half  _Grain;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 metal      : TEXCOORD0;
                half2  edges      : TEXCOORD1;
                half4  color      : COLOR;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS       : SV_POSITION;
                float2 metal            : TEXCOORD0;
                centroid half3 side     : TEXCOORD1; // where on its side, how much light gets there
                centroid half3 mirror   : TEXCOORD2; // where it looks, seen from the camera: its place in the matcap
                centroid half3 normalWS : TEXCOORD3;
                centroid half4 haze     : TEXCOORD4;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;

                // Bends with the world, see BendWorld.shader.
                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float  depth      = positionWS.z - _WorldSpaceCameraPos.z;
                positionWS.y     -= depth * depth * _Curvature;

                // Bent outwards, the flat sides mirror more than one spot, and the glints wander over them.
                float3 view  = -normalize(TransformWorldToView(positionWS));
                float3 right = normalize(float3(view.z, 0.0, -view.x));
                float3 bent  = mul((float3x3)UNITY_MATRIX_MV, input.normalOS + input.positionOS * _Bulge);

                output.positionCS = TransformWorldToHClip(positionWS);
                output.haze       = GetHaze(positionWS - _WorldSpaceCameraPos, 0.0);
                output.mirror     = half3(dot(right, bent), dot(cross(view, right), bent), dot(view, bent));
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.metal      = input.metal;
                output.side       = half3(input.edges * 2.0 - 1.0, input.color.r);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.metal);
                half4 fine   = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.metal * _FineScale + 0.37);
                half  light  = input.side.z;

                // Close to the edges of a side.
                half edge = max(abs(input.side.x), abs(input.side.y));
                edge     *= edge;
                edge     *= edge;
                half worn = saturate(edge * edge * edge + (noise.r - 0.6) * edge) * _Worn;

                // Rust grows in patches with a crumbly border, and the gold around them is stained.
                half growth = (1.0 - noise.a) * 0.6 + (1.0 - fine.a) * 0.55 - fine.g * 0.18;
                growth     += (1.0 - light) * _RustInside - worn * 0.3 + _Rust * 0.6 - 0.92;
                half stain  = smoothstep(-0.07, 0.04, growth);
                half rust   = smoothstep(0.0, 0.05, growth);

                half3 mirror = input.mirror;
                mirror      += (half3(noise.r, fine.a, fine.r) - half3(0.63, 0.56, 0.63)) * _Dents;
                mirror.x    += (noise.b - 0.2) * _Scratches * 0.5;
                half2 spot   = normalize(mirror).xy * 0.48 + 0.5;

                // Inside, the gold mostly mirrors other gold, so it does not only get darker but also more golden.
                half3 gold   = SAMPLE_TEXTURE2D(_Matcap, sampler_Matcap, spot).rgb;
                gold        *= lerp(_GoldInside.rgb, _Gold.rgb, light);
                gold        += _WornGold.rgb * worn * light * 0.3;
                gold        *= lerp(half3(1.0, 1.0, 1.0), _Stain.rgb, stain);

                Light mainLight = GetMainLight();
                half3 bumpy     = input.normalWS + (half3(fine.r, fine.a, fine.g) - half3(0.63, 0.56, 0.4)) * _Grain;
                half  grain     = saturate(growth * 2.2 + (fine.g - 0.4) * _Grain);
                half3 crust     = lerp(_RustDark.rgb, _RustLight.rgb, grain);
                half  sun       = saturate(dot(normalize(bumpy), mainLight.direction) * 0.7 + 0.3);
                crust          *= mainLight.color * sun + _FillLight.rgb;

                half3 color = lerp(gold, crust * light, rust);
                return half4(color * (1.0 - input.haze.a) + input.haze.rgb, 1.0);
            }
            ENDHLSL
        }
    }
}
