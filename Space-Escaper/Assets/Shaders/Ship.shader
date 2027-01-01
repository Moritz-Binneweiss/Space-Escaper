// The ships: painted metal and glass in the light of the sun, half drawn and half real like the rocks and the hangar.
//
// The mesh brings:
//   normal  flat on the plates, the broken edges between them lead from one side to the next
//   uv0     the color, a field of PixPal. The vertex shader reads it, with its glow and how much it shines: paint not
//           at all, bare metal more, glass most. All corners of a face have the same one, but for the fruits of the
//           Yucao: there every corner has its own, and the colors run into each other
//   uv1     where on the metal a point is, in units, there the shader looks up its noise
//   color   how much daylight gets there in r, how much light of the engine in g and 1 on its embers, 1 on the broken
//           edges in b (on the clouds of a planet: 1 where they are only fog) and a random number per plate in a
// The noise has billows in r, scratches in b and slow clouds in a.
Shader "ANIMO/Ship"
{
    Properties
    {
        [NoScaleOffset] _Palette ("PixPal, Color", 2D) = "white" {}
        [NoScaleOffset] _PaletteGlow ("PixPal, Glow", 2D) = "black" {}
        [NoScaleOffset] _PaletteShine ("PixPal, Attributes", 2D) = "black" {}
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise per Unit", Range(0.05, 4)) = 1.1

        [Header(Paint)]
        _Tones ("Shades of the Plates", Range(0, 1)) = 0.12
        _Dirt ("Dirt", Range(0, 1)) = 0.35
        _Scratches ("Scratches", Range(0, 1)) = 0.2
        _Worn ("Worn Edges", Range(0, 1)) = 0.4
        _Metal ("Metal under the Paint", Color) = (0.72, 0.74, 0.77, 1)

        [Header(Light)]
        _Shadow ("Light in the Shadow", Range(0, 2)) = 1
        _FillLight ("From all Sides", Color) = (0.05, 0.06, 0.08, 1)
        _Shine ("Shine of the Sun", Range(0, 2)) = 0.35
        _Sharpness ("Sharpness of the Shine", Range(4, 128)) = 24
        _SkyLight ("Mirrored Glow of Space", Color) = (0.2, 0.36, 0.75, 1)
        _RimLight ("Light along the Outline", Color) = (0.2, 0.25, 0.34, 1)
        _EngineColor ("From the Engine", Color) = (1, 0.42, 0.13, 1)
        _Glow ("Brightness of Lamps and Embers", Range(0, 3)) = 1
        _Embers ("Embers without the Engine", Range(0, 1)) = 0.35

        [Header(World)]
        _Curvature ("Curvature", Float) = 0.001

        // Always. Equal for the planets of the data cards, seen only in the window of their card (CardWindow.shader).
        [Enum(UnityEngine.Rendering.CompareFunction)] _WindowTest ("Test against the Window of a Card", Float) = 8

        // Zero and 1 cover what is behind. One Minus Src Alpha and less let it shine through, as in the clouds of these
        // planets.
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Light from behind", Float) = 0
        _Opacity ("How much it covers", Range(0, 1)) = 1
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
            Blend One [_DstBlend]

            Stencil
            {
                Ref 64
                ReadMask 64
                Comp [_WindowTest]
            }

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Space.hlsl"

            TEXTURE2D(_Palette);
            SAMPLER(sampler_Palette);
            TEXTURE2D(_PaletteGlow);
            TEXTURE2D(_PaletteShine);
            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _Metal;
                half4 _FillLight;
                half4 _SkyLight;
                half4 _RimLight;
                half4 _EngineColor;
                float _NoiseScale;
                float _Curvature;
                half  _Tones;
                half  _Dirt;
                half  _Scratches;
                half  _Worn;
                half  _Shadow;
                half  _Shine;
                half  _Sharpness;
                half  _Glow;
                half  _Embers;
                half  _Opacity;
            CBUFFER_END

            // How far the fire of the engine burns, from 0 to 1. EngineFlame sets it for all ships.
            half _EngineLight;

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
                float3 view             : TEXCOORD0; // to the camera
                centroid half3 normalWS : TEXCOORD1;
                float2 place            : TEXCOORD2; // where on the metal
                centroid half4 light    : TEXCOORD3; // daylight, light of the engine, broken edge, shine
                centroid half3 paint    : TEXCOORD4;
                centroid half3 glow     : TEXCOORD5;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 position = TransformObjectToWorld(input.positionOS);
                position.y     -= GetBend(position, _Curvature);

                float flicker     = 0.87 + 0.13 * sin(_Time.y * 41.0 + 2.0 * sin(_Time.y * 23.0));
                output.positionCS = TransformWorldToHClip(position);
                output.view       = _WorldSpaceCameraPos - position;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.place      = input.place * _NoiseScale;
                output.light.x    = input.color.r;
                output.light.y    = input.color.g * input.color.g * _EngineLight * flicker;
                output.light.z    = input.color.b;
                output.light.w    = SAMPLE_TEXTURE2D_LOD(_PaletteShine, sampler_Palette, input.paint, 0).g;
                output.paint      = SAMPLE_TEXTURE2D_LOD(_Palette, sampler_Palette, input.paint, 0).rgb;
                output.paint     *= 1.0 + (input.color.a - 0.5) * _Tones;
                output.glow       = SAMPLE_TEXTURE2D_LOD(_PaletteGlow, sampler_Palette, input.paint, 0).rgb;
                output.glow      *= _Glow * lerp(1.0, lerp(_Embers, flicker, _EngineLight), step(0.99, input.color.g));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place);
                half4 slow   = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place * 0.27);
                half3 normal = normalize(input.normalWS);
                half3 view   = SafeNormalize(input.view);
                half  light  = input.light.x;
                half  shine  = input.light.w;
                half  isPaint = saturate(1.0 - 2.0 * shine);

                // Dirt gathers in the corners and in slow patches, the broken edges have lost their paint. Scratches
                // would be too loud on dark paint.
                half  dirt    = saturate((0.75 - light) * 0.8 + (0.56 - slow.a) * 0.3 + (0.6 - noise.a) * 0.2)
                              * _Dirt;
                half  worn    = saturate(input.light.z * (0.4 + 1.1 * noise.r)) * _Worn;
                half  scratch = noise.b * _Scratches * saturate(1.6 - 2.0 * noise.a)
                              * saturate(0.3 + 2.0 * input.paint.g);
                half3 albedo  = input.paint * (1.0 - dirt);
                albedo        = lerp(albedo, _Metal.rgb * (0.35 + 0.65 * input.paint),
                                     saturate(worn + scratch) * isPaint);

                Light mainLight = GetMainLight();
                half  sun       = saturate(dot(normal, mainLight.direction)) * light;
                half3 halfway   = SafeNormalize(mainLight.direction + view);
                half  gloss     = _Shine * (0.75 + 0.4 * noise.r) * (1.0 - dirt) * (1.0 + 2.0 * shine);
                half  glint     = pow(saturate(dot(normal, halfway)), _Sharpness * (1.0 + 3.0 * shine)) * gloss * sun;

                // Space is dark but for the glow ahead. Glass mirrors it clearly, paint only near its outline.
                half  outline = 1.0 - saturate(dot(normal, view));
                half  rim     = outline * outline * outline;
                half  ahead   = dot(reflect(-view, normal), half3(0.0, -0.2, 0.98)) - 1.0;
                half  mirror  = exp2(5.0 * ahead) * (saturate(7.7 * shine - 5.8) + 0.15 * shine + 0.25 * rim);

                half3 fill  = SampleSH(normal) * _Shadow + _FillLight.rgb;
                half3 color = albedo * (mainLight.color * sun + fill * light + _EngineColor.rgb * input.light.y)
                            + mainLight.color * glint
                            + (_SkyLight.rgb * mirror + _RimLight.rgb * rim) * light;

                // Clouds get thinner towards their outline, fog is thin everywhere.
                half cover = saturate(1.0 - (1.0 - _Opacity) * (1.0 + outline + input.light.z));
                return half4((color + input.glow) * cover, cover);
            }
            ENDHLSL
        }
    }
}
