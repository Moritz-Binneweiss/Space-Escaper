// The spaceport: painted metal in the light of the sun and of its own energy, half drawn and half real like the ships
// and the hangar. It does not bend with the world, it only stands where the ship takes off.
//
// The mesh brings:
//   normal  flat on the plates, the broken edges between them lead from one side to the next
//   uv0     the color, a field of PixPal. All corners of a face have the same one, so the vertex shader reads it
//   uv1     where on the metal a point is, in units, there the shader looks up its noise
//   uv2     whether the sun gets there in x. In y, on lamps, how far the energy has come so far, in units. 0 stays as
//           it is, and below 0 the lamp blinks, each one at its own time
//   color   how open a place is in r, how much light of the energy gets there in g, a random number per plate in a.
//           In b 1 on the broken edges, and on the lamps 1 at their border and 0 in their middle
// The noise has billows in r, scratches in b and slow clouds in a.
Shader "ANIMO/Spaceport"
{
    Properties
    {
        [NoScaleOffset] _Palette ("PixPal, Color", 2D) = "white" {}
        [NoScaleOffset] _PaletteGlow ("PixPal, Glow", 2D) = "black" {}
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise per Unit", Range(0.02, 2)) = 0.16

        [Header(Paint)]
        _Tones ("Shades of the Plates", Range(0, 1)) = 0.12
        _Dirt ("Dirt", Range(0, 1)) = 0.35
        _Scratches ("Scratches", Range(0, 1)) = 0.1
        _Worn ("Worn Edges", Range(0, 1)) = 0.45
        _Metal ("Metal under the Paint", Color) = (0.72, 0.74, 0.77, 1)

        [Header(Light)]
        _Shadow ("Light in the Shadow", Range(0, 2)) = 1
        _FillLight ("From all Sides", Color) = (0.05, 0.06, 0.08, 1)
        _Shine ("Shine of the Sun", Range(0, 2)) = 0.3
        _Sharpness ("Sharpness of the Shine", Range(4, 128)) = 20
        _RimLight ("Light along the Outline", Color) = (0.12, 0.16, 0.24, 1)
        _EnergyLight ("From the Energy", Color) = (0.16, 0.5, 1, 1)
        _EnergyStrength ("Strength of this Light", Range(0, 4)) = 1.2
        [Toggle] _SunEverywhere ("Sun everywhere, for Meshes without uv2", Float) = 0

        [Header(Lamps)]
        _Glow ("Brightness", Range(0, 3)) = 1.1
        _Windows ("Difference between Windows", Range(0, 1)) = 0.7
        _Pulse ("Strength of the Pulses", Range(0, 1)) = 0.5
        _PulseWay ("Way between two Pulses", Float) = 26
        _PulseSpeed ("Units per Second", Float) = 11
        _Blink ("Seconds between two Signals", Float) = 2.4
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
                half4 _Metal;
                half4 _FillLight;
                half4 _RimLight;
                half4 _EnergyLight;
                float _NoiseScale;
                float _PulseWay;
                float _PulseSpeed;
                float _Blink;
                half  _Tones;
                half  _Dirt;
                half  _Scratches;
                half  _Worn;
                half  _Shadow;
                half  _Shine;
                half  _Sharpness;
                half  _EnergyStrength;
                half  _SunEverywhere;
                half  _Glow;
                half  _Windows;
                half  _Pulse;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 paint      : TEXCOORD0;
                float2 place      : TEXCOORD1;
                float2 extra      : TEXCOORD2;
                half4  color      : COLOR;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS       : SV_POSITION;
                float3 view             : TEXCOORD0; // to the camera
                centroid half3 normalWS : TEXCOORD1;
                float2 place            : TEXCOORD2; // where on the metal
                centroid half4 light    : TEXCOORD3; // how open, energy, broken edge or border of a lamp, sun
                centroid half3 paint    : TEXCOORD4;
                centroid half4 glow     : TEXCOORD5; // the color of the lamp, and how strong its pulses are
                centroid float flow     : TEXCOORD6; // how many pulses are on the way to this point
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 position   = TransformObjectToWorld(input.positionOS);
                float2 extra      = lerp(input.extra, float2(1.0, 0.0), _SunEverywhere);
                output.positionCS = TransformWorldToHClip(position);
                output.view       = _WorldSpaceCameraPos - position;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.place      = input.place * _NoiseScale;
                output.light.xyz  = half3(input.color.r, input.color.g * input.color.g, input.color.b);
                output.light.w    = extra.x;
                output.paint      = SAMPLE_TEXTURE2D_LOD(_Palette, sampler_Palette, input.paint, 0).rgb;
                output.paint     *= 1.0 + (input.color.a - 0.5) * _Tones;

                // A signal lamp flashes for a moment and goes on glowing faintly.
                float time        = _Time.y / _Blink + extra.y;
                half  flash       = exp2(-9.0 * frac(time)) + 0.12;
                output.glow.rgb   = SAMPLE_TEXTURE2D_LOD(_PaletteGlow, sampler_Palette, input.paint, 0).rgb;
                output.glow.rgb  *= _Glow * (extra.y < -0.5 ? flash : 1.0);

                // Not every window is equally bright.
                output.glow.rgb  *= 1.0 + (input.color.a - 0.5) * _Windows * (1.0 - output.glow.b);
                output.glow.a     = _Pulse * step(0.5, extra.y);
                output.flow       = (extra.y - _Time.y * _PulseSpeed) / _PulseWay;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place);
                half4 slow   = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place * 0.27);
                half3 normal = normalize(input.normalWS);
                half3 view   = SafeNormalize(input.view);
                half  light  = input.light.x;

                // Dirt gathers in the corners and in slow patches, the broken edges have lost their paint.
                half  dirt    = saturate((0.75 - light) * 0.6 + (0.56 - slow.a) * 0.4 + (0.6 - noise.a) * 0.2) * _Dirt;
                half  worn    = saturate(input.light.z * (0.4 + 1.1 * noise.r)) * _Worn;
                half  scratch = noise.b * _Scratches * saturate(1.6 - 2.0 * noise.a) * saturate(2.0 * input.paint.g);
                half3 albedo  = input.paint * (1.0 - dirt);
                albedo        = lerp(albedo, _Metal.rgb * (0.35 + 0.65 * input.paint), saturate(worn + scratch));

                Light mainLight = GetMainLight();
                half  sun       = saturate(dot(normal, mainLight.direction)) * input.light.w * (0.45 + 0.55 * light);
                half3 halfway   = SafeNormalize(mainLight.direction + view);
                half  gloss     = _Shine * (0.75 + 0.4 * noise.r) * (1.0 - dirt);
                half  glint     = pow(saturate(dot(normal, halfway)), _Sharpness) * gloss * sun;
                half  outline   = 1.0 - saturate(dot(normal, view));
                half  rim       = outline * outline * outline;

                half3 fill   = SampleSH(normal) * _Shadow + _FillLight.rgb;
                half3 energy = _EnergyLight.rgb * (input.light.y * _EnergyStrength);
                half3 color  = albedo * (mainLight.color * sun + fill * light + energy)
                             + mainLight.color * glint
                             + _RimLight.rgb * (rim * light);

                // The lamps: their middle is almost white. The energy runs through them in pulses with a bright head.
                half  core   = 1.0 - input.light.z;
                half  isLamp = step(0.01, dot(input.glow.rgb, 1.0));
                half  behind = frac(-input.flow);
                half  pulse  = (exp2(-7.0 * behind) + exp2(-60.0 * (1.0 - behind))) * input.glow.a;
                half3 lamp   = input.glow.rgb * (1.0 - 0.35 * input.glow.a + pulse);
                lamp         = lerp(lamp, half3(1.0, 1.0, 1.0), (0.14 + 0.6 * pulse) * core * core * input.glow.b);
                return half4(lerp(color, lamp, isLamp), 1.0);
            }
            ENDHLSL
        }
    }
}
