// The wreck of the explosion: torn metal with paint, scratches and soot. The sun glints on it, the fire lights it from
// the side it comes from, and it glows where it tore until it has cooled down. The rocks use it without the shine.
// ShipWreck.cs sets the paint, so the pieces have the colors of the ship that crashed.
//
// The mesh brings:
//   uv     where on the metal a point is, there the shader looks up its noise
//   color  the brightness in r, the share of the hull paint in g and of the stripe paint in b, the rest is bare metal.
//          The damage in a: 0 is clean, 0.5 is burnt black and 1 is torn and glows
// The particle system brings, behind the UV and in this order:
//   Custom1.x  heat, from 1 (white hot) to 0
//   Custom1.y  nothing, it only fills the vector
//   velocity and a random number
// The noise has billows in r, scratches in b and slow clouds in a.
Shader "ANIMO/ExplosionWreck"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise Scale", Range(0.2, 6)) = 1

        [Header(Paint)]
        _HullColor ("Hull", Color) = (0.66, 0.72, 0.78, 1)
        _StripeColor ("Stripes", Color) = (0.88, 0.23, 0.2, 1)

        [Header(Metal)]
        _MetalColor ("Metal without Paint", Color) = (0.9, 1, 1, 1)
        _Shine ("Shine", Range(0, 4)) = 2.2
        _Sharpness ("Sharpness of the Shine", Range(4, 128)) = 42
        _Wear ("Scratches", Range(0, 1)) = 0.5
        _Dirt ("Dirt", Range(0, 1)) = 0.35
        _BareMetal ("Metal in the Scratches", Color) = (0.78, 0.76, 0.72, 1)
        _Soot ("Soot", Color) = (0.13, 0.115, 0.105, 1)

        [Header(Light)]
        _FillLight ("From all Sides", Color) = (0.2, 0.22, 0.27, 1)
        _RimLight ("Along the Outline", Color) = (0.3, 0.36, 0.46, 1)
        _FireLight ("From the Fire", Color) = (1, 0.55, 0.24, 1)
        _FireStrength ("Strength of the Fire", Range(0, 6)) = 2.2

        [Header(Glow where it tore)]
        _HotTint ("Glow when hot", Color) = (1, 0.53, 0.2, 1)
        _CoolTint ("Glow when cooler", Color) = (1, 0.2, 0.02, 1)
        _Brightness ("Brightness", Range(0, 40)) = 11
        _Uneven ("Uneven", Range(0, 2)) = 1.4

        [Header(World)]
        _Curvature ("Curvature", Float) = 0.001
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

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _HullColor;
                half4 _StripeColor;
                half4 _MetalColor;
                half4 _BareMetal;
                half4 _Soot;
                half4 _FillLight;
                half4 _RimLight;
                half4 _FireLight;
                half4 _HotTint;
                half4 _CoolTint;
                half  _NoiseScale;
                half  _Shine;
                half  _Sharpness;
                half  _Wear;
                half  _Dirt;
                half  _FireStrength;
                half  _Brightness;
                half  _Uneven;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                half4  color      : COLOR;
                float4 metal      : TEXCOORD0; // where on the metal, heat, nothing
                float4 flight     : TEXCOORD1; // velocity, random number
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS       : SV_POSITION;
                float3 positionWS       : TEXCOORD0;
                centroid half3 normalWS : TEXCOORD1;
                centroid half4 color    : TEXCOORD2;
                float3 place            : TEXCOORD3; // where on the metal, how much of it is paint
                centroid half4 outwards : TEXCOORD4; // away from the fire, heat
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;

                // Bends with the world, see BendWorld.shader.
                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float  depth      = positionWS.z - _WorldSpaceCameraPos.z;
                positionWS.y     -= depth * depth * _Curvature;

                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionWS = positionWS;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                half3 paint       = lerp(_MetalColor.rgb, _HullColor.rgb, input.color.g);
                paint             = lerp(paint, _StripeColor.rgb, input.color.b);
                output.color      = half4(paint * FastSRGBToLinear(input.color.r), input.color.a);
                output.place.xy   = input.metal.xy * _NoiseScale + input.flight.w * float2(3.1, 7.7);
                output.place.z    = max(input.color.g, input.color.b);
                output.outwards   = half4(SafeNormalize(input.flight.xyz), input.metal.z);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place.xy);
                half3 normal = normalize(input.normalWS);
                half3 view   = SafeNormalize(_WorldSpaceCameraPos - input.positionWS);
                half3 paint  = input.color.rgb;
                half  damage = input.color.a;
                half  heat   = max(input.outwards.w, 0.0);

                // Soot spreads in patches from where it tore. Further out the paint is scratched, dark paint less:
                // scratches show more there. Paint shines less than metal.
                half  soot   = saturate((damage * 2.4 + (0.62 - noise.a) * 1.1 * saturate(damage * 8.0) - 0.25) * 1.6);
                half  worn   = _Wear * input.place.z * saturate(dot(paint, half3(0.6, 0.6, 0.6)) + 0.15);
                half  bare   = noise.b * worn * (1.0 - soot);
                half3 albedo = lerp(paint * (1.0 - _Dirt * (1.0 - noise.a)), _BareMetal.rgb, bare);
                albedo       = lerp(albedo, _Soot.rgb, soot);
                half  gloss  = _Shine * (1.0 - 0.7 * input.place.z) * (1.0 - soot * 0.82) * (0.55 + 0.6 * noise.r);

                Light mainLight = GetMainLight();
                half  sun       = saturate(dot(normal, mainLight.direction));
                half3 halfway   = SafeNormalize(mainLight.direction + view);
                half  glint     = pow(saturate(dot(normal, halfway)), _Sharpness) * gloss * saturate(sun * 4.0);

                // The fire is where the piece comes from: it lights that side and mirrors itself in the metal.
                half3 toFire  = -input.outwards.xyz;
                half  mirror  = pow(saturate(dot(reflect(-view, normal), toFire)), 6.0) * gloss;
                half  flames  = (saturate(dot(normal, toFire) * 0.8 + 0.15) + mirror) * heat * heat * _FireStrength;
                half  outline = 1.0 - saturate(dot(normal, view));

                half3 color = albedo * (mainLight.color * sun + SampleSH(normal) + _FillLight.rgb)
                            + mainLight.color * glint
                            + (albedo * 0.7 + 0.12) * _FireLight.rgb * flames
                            + _RimLight.rgb * (outline * outline * outline * (0.25 + 0.5 * gloss));

                // The same light as in ExplosionFire.shader: it grows much faster than the heat and burns out.
                half  glow  = heat * saturate((damage - 0.55) * 2.4 - (1.0 - noise.r * 0.6 - noise.a * 0.6) * _Uneven);
                half3 tint  = lerp(_CoolTint.rgb, _HotTint.rgb, saturate(glow));
                color      += 1.0 - exp(-tint * (_Brightness * glow * glow * glow));
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}
