// The hangar and its platform: painted metal in the light of its lamps, half drawn and half real like the rocks.
//
// The mesh brings:
//   normal  flat on the plates, the broken edges between them lead from one side to the next
//   uv0     the color, a field of PixPal. All corners of a face have the same one, so the vertex shader reads it
//   uv1     where on the metal a point is, in units, there the shader looks up its noise
//   color   how much light gets there in r, the light of the lamps in g, a random number per plate in a. In b 1 on the
//           broken edges, and on the lamps 1 at their border and 0 in their middle
// The noise has billows in r, scratches in b and slow clouds in a.
Shader "ANIMO/Hangar"
{
    Properties
    {
        [NoScaleOffset] _Palette ("PixPal, Color", 2D) = "white" {}
        [NoScaleOffset] _PaletteGlow ("PixPal, Glow", 2D) = "black" {}
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise per Unit", Range(0.05, 2)) = 0.42

        [Header(Paint)]
        _Tones ("Shades of the Plates", Range(0, 1)) = 0.1
        _Dirt ("Dirt", Range(0, 1)) = 0.35
        _Scratches ("Scratches", Range(0, 1)) = 0.16
        _Worn ("Worn Edges", Range(0, 1)) = 0.55
        _Metal ("Metal under the Paint", Color) = (0.72, 0.74, 0.77, 1)

        [Header(Light)]
        _Shadow ("Light in the Shadow", Range(0, 2)) = 0.9
        _FillLight ("From all Sides", Color) = (0.17, 0.19, 0.24, 1)
        _FrontLight ("From behind the Camera", Color) = (0.42, 0.45, 0.52, 1)
        _LampLight ("From the Lamps", Color) = (0.42, 0.74, 1, 1)
        _LampStrength ("Strength of the Lamps", Range(0, 4)) = 1.1
        _Glow ("Brightness of the Lamps", Range(0, 3)) = 1.15
        _Shine ("Shine", Range(0, 2)) = 0.5
        _Sharpness ("Sharpness of the Shine", Range(4, 128)) = 28

        [Header(Mirror Image of the Window)]
        _Mirror ("Strength", Range(0, 4)) = 1.6
        _Blur ("Blur per Unit", Range(0, 0.3)) = 0.05
        _Window ("Middle x and y, Half of its Width, z", Vector) = (39.78, 23.5, 5.6, -51)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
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

            TEXTURE2D(_Palette);
            SAMPLER(sampler_Palette);
            TEXTURE2D(_PaletteGlow);
            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                float4 _Window;
                half4  _Metal;
                half4  _FillLight;
                half4  _FrontLight;
                half4  _LampLight;
                float  _NoiseScale;
                half   _Tones;
                half   _Dirt;
                half   _Scratches;
                half   _Worn;
                half   _Shadow;
                half   _LampStrength;
                half   _Glow;
                half   _Shine;
                half   _Sharpness;
                half   _Mirror;
                float  _Blur;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 paint      : TEXCOORD0;
                float2 place      : TEXCOORD1;
                half4  color      : COLOR;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS       : SV_POSITION;
                float3 positionWS       : TEXCOORD0;
                centroid half3 normalWS : TEXCOORD1;
                float2 place            : TEXCOORD2; // where on the metal
                centroid half3 light    : TEXCOORD3; // daylight, light of the lamps, broken edge
                centroid half3 paint    : TEXCOORD4;
                centroid half3 glow     : TEXCOORD5;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionWS = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(output.positionWS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.place      = input.place * _NoiseScale;
                output.light      = half3(input.color.r, input.color.g * input.color.g, input.color.b);
                output.paint      = SAMPLE_TEXTURE2D_LOD(_Palette, sampler_Palette, input.paint, 0).rgb;
                output.paint     *= 1.0 + (input.color.a - 0.5) * _Tones;
                output.glow       = SAMPLE_TEXTURE2D_LOD(_PaletteGlow, sampler_Palette, input.paint, 0).rgb;
                return output;
            }

            // The lamps around the window shine back from smooth metal. Where the reflected line of sight meets the
            // window, its distance to the frame tells how bright it is there. The longer the way, the more it blurs.
            half GetMirrorImage(float3 position, half3 view, half3 normal)
            {
                float3 mirrored = reflect(-view, normal);
                float  way      = (_Window.w - position.z) / min(mirrored.z, -0.01);
                float2 hit      = abs(position.xy + mirrored.xy * way - _Window.xy) - (_Window.z - 1.1);
                float  apart    = length(max(hit, 0.0)) + min(max(hit.x, hit.y), 0.0) - 1.1;
                float  width    = 0.3 + _Blur * way;
                apart          /= width;
                return mirrored.z < 0.0 ? 0.3 / width * exp2(-apart * apart) : 0.0;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place);
                half4 slow   = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place * 0.27);
                half3 normal = normalize(input.normalWS);
                half3 view   = SafeNormalize(_WorldSpaceCameraPos - input.positionWS);
                half  light  = input.light.x;

                // Dirt gathers in the corners and in slow patches, the broken edges have lost their paint.
                half  dirt   = saturate((0.75 - light) * 0.8 + (0.56 - slow.a) * 0.22 + (0.6 - noise.a) * 0.2) * _Dirt;
                half  worn   = saturate(input.light.z * (0.4 + 1.1 * noise.r)) * _Worn;
                half  scratch = noise.b * _Scratches * saturate(1.6 - 2.0 * noise.a);
                half3 albedo = input.paint * (1.0 - dirt);
                albedo       = lerp(albedo, _Metal.rgb * (0.35 + 0.65 * input.paint), saturate(worn + scratch));

                Light mainLight = GetMainLight();
                half  sun       = saturate(dot(normal, mainLight.direction)) * light;
                half3 halfway   = SafeNormalize(mainLight.direction + view);
                half  gloss     = _Shine * (0.75 + 0.4 * noise.r) * (1.0 - dirt);
                half  glint     = pow(saturate(dot(normal, halfway)), _Sharpness) * gloss * sun;
                half  outline   = 1.0 - saturate(dot(normal, view));
                half  mirror    = GetMirrorImage(input.positionWS, view, normal) * (0.35 + outline) * gloss * _Mirror;

                half3 fill  = SampleSH(normal) * _Shadow + _FillLight.rgb + _FrontLight.rgb * saturate(normal.z);
                half3 lamps = _LampLight.rgb * (input.light.y * _LampStrength);
                half3 color = albedo * (mainLight.color * sun + fill * light + lamps)
                            + mainLight.color * glint
                            + _LampLight.rgb * (mirror * light);

                // The lamps themselves: almost white in the middle, their color at the border.
                half  core  = 1.0 - input.light.z;
                half  isLamp = step(0.02, input.glow.b);
                half3 lamp  = lerp(input.glow, half3(1.0, 1.0, 1.0), 0.32 * core * core) * _Glow;
                return half4(lerp(color, lamp, isLamp), 1.0);
            }
            ENDHLSL
        }
    }
}
