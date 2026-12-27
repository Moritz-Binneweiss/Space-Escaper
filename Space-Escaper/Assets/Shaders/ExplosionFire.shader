// Fire and smoke of the explosion: lumps of small facets, drawn as soft shells. They cool down from white over yellow,
// orange and red to smoke, glow longest in the creases between their billows and tear apart in the end.
//
// The mesh brings:
//   uv.x   0 on top of a billow and 1 in the crease between two of them
//   uv.y   when a point tears, from 0 (first) to 1 (last)
//   color  where on the lump a point is, there the shader looks up its noise
// The particle system brings, behind the UV and in this order:
//   Custom1.x  heat, from 1 (white hot) over 0 (a few embers) to -0.4 (smoke)
//   Custom1.y  how much has torn, from 0 to 1
//   velocity, a random number and the middle of the lump
// The noise has billows in r, flames in g and slow clouds in a.
Shader "ANIMO/ExplosionFire"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise Scale", Range(0.2, 4)) = 1.05

        [Header(Color of the fire)]
        _HotTint ("Glow when hot", Color) = (1, 0.5, 0.17, 1)
        _CoolTint ("Glow when cooler", Color) = (1, 0.2, 0.02, 1)
        _CoolPeak ("Brightest when cooler", Color) = (1, 0.72, 0.34, 1)
        _Brightness ("Brightness", Range(0, 40)) = 10

        [Header(Differences in heat)]
        _CreaseHeat ("In the Creases", Range(0, 1)) = 0.45
        _CoreHeat ("Middle to Outline", Range(0, 1)) = 0.42
        _FacetHeat ("Between Facets", Range(0, 0.5)) = 0.17
        _DetailHeat ("Fine Structure", Range(0, 1.5)) = 0.28
        _PatchHeat ("Large Patches", Range(0, 1.5)) = 0.68
        _Boil ("Boiling", Range(0, 1)) = 0.3

        [Header(Smoke)]
        _SmokeColor ("Smoke", Color) = (0.41, 0.35, 0.32, 1)
        _SootColor ("Smoke inside the Fire", Color) = (0.27, 0.14, 0.09, 1)
        _FillLight ("Light from all Sides", Color) = (0.25, 0.25, 0.28, 1)
        _FireLight ("Light from the Fire", Color) = (1, 0.45, 0.15, 1)
        _Facets ("Flat Facets", Range(0, 1)) = 0.55

        [Header(Opacity)]
        _Density ("Density", Range(0, 12)) = 5.5
        _SmokeDensity ("Share of it for Smoke", Range(0, 1)) = 0.3
        _FlameOpacity ("Opacity of bright Fire", Range(0, 1)) = 0.75
        _Outline ("Frayed Outline", Range(0, 2)) = 1
        _TearWidth ("Soft Tears", Range(0.02, 1)) = 0.3
        _TearNoise ("Fine Tears", Range(0, 1)) = 0.45

        [Header(World)]
        _Curvature ("Curvature", Float) = 0.001
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            // Fire adds its light, smoke covers what is behind it. Premultiplied alpha does both at once.
            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _HotTint;
                half4 _CoolTint;
                half4 _CoolPeak;
                half4 _SmokeColor;
                half4 _SootColor;
                half4 _FillLight;
                half4 _FireLight;
                half  _NoiseScale;
                half  _Brightness;
                half  _CreaseHeat;
                half  _CoreHeat;
                half  _FacetHeat;
                half  _DetailHeat;
                half  _PatchHeat;
                half  _Boil;
                half  _Facets;
                half  _Density;
                half  _SmokeDensity;
                half  _FlameOpacity;
                half  _Outline;
                half  _TearWidth;
                half  _TearNoise;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                half4  color      : COLOR;
                float4 lump       : TEXCOORD0; // crease, when it tears, heat, how much has torn
                float4 flight     : TEXCOORD1; // velocity, random number
                float3 center     : TEXCOORD2;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS          : SV_POSITION;
                float3 positionWS          : TEXCOORD0;
                centroid half3 normalWS    : TEXCOORD1;
                centroid half4 lump        : TEXCOORD2;
                float3 place               : TEXCOORD3;
                centroid half3 weights     : TEXCOORD4;
                centroid half3 outwards    : TEXCOORD5;
                centroid half middle       : TEXCOORD6;
                nointerpolation half facet : TEXCOORD7;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;

                float3 positionWS = TransformObjectToWorld(input.positionOS);
                half3  fromCenter = SafeNormalize(positionWS - TransformObjectToWorld(input.center));
                output.middle     = dot(fromCenter, SafeNormalize(_WorldSpaceCameraPos - positionWS));

                // Bends with the world, see BendWorld.shader.
                float  depth      = positionWS.z - _WorldSpaceCameraPos.z;
                positionWS.y     -= depth * depth * _Curvature;

                output.positionCS = TransformWorldToHClip(positionWS);
                output.positionWS = positionWS;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.outwards   = SafeNormalize(input.flight.xyz);
                output.lump       = input.lump;
                // A number per triangle: uv.y differs in every vertex, and the triangle keeps that of one of them.
                output.facet      = frac(input.lump.y * 61.7) - 0.5;

                // The noise lies on the lump from three sides. It grows while the lump cools down, so the fire boils.
                half3 place       = input.color.rgb - 0.5;
                half3 weights     = place * place;
                weights          *= weights;
                output.weights    = weights / dot(weights, 1.0);
                output.place      = place * (_NoiseScale * (1.0 + _Boil * input.lump.z))
                                  + input.flight.w * float3(3.1, 7.7, 5.3);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place.yz) * input.weights.x
                             + SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place.zx) * input.weights.y
                             + SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place.xy) * input.weights.z;
                half  crease = input.lump.x;
                half  heat   = input.lump.z;
                half  torn   = input.lump.w;

                half3 view         = SafeNormalize(_WorldSpaceCameraPos - input.positionWS);
                half3 smoothNormal = normalize(input.normalWS);
                half3 flatNormal   = normalize(cross(ddy(input.positionWS), ddx(input.positionWS)));
                // A facet seen exactly from the side has no direction (see Asteroid.shader).
                flatNormal         = IsFinite(dot(flatNormal, flatNormal)) ? flatNormal : smoothNormal;
                // Which way the derivatives point depends on the graphics API.
                flatNormal         = dot(flatNormal, smoothNormal) < 0.0 ? -flatNormal : flatNormal;
                half  facing       = saturate(dot(lerp(smoothNormal, flatNormal, _Facets * 0.35), view));

                // Solid in the middle, thinner towards the outline, which the noise frays, and torn into pieces.
                half  rim       = saturate(facing * 1.2);
                half  solid     = smoothstep(0.35, 0.85, input.middle);
                half  fray      = (noise.r * 0.6 + noise.a * 0.4 - 0.6) * _Outline;
                half  frayed    = smoothstep(0.0, 0.55, input.middle + 0.12 + fray);
                half  left      = lerp(input.lump.y, noise.a, _TearNoise) - lerp(-_TearWidth, 1.0, torn);
                half  thickness = lerp(rim * rim * rim, 1.0, solid) * frayed * saturate(left / _TearWidth)
                                * (1.0 - torn * 0.7) * lerp(_SmokeDensity, 1.0, saturate(heat * 2.0 + 0.5))
                                * (0.55 + 0.75 * noise.r);
                half  alpha     = 1.0 - exp(-_Density * thickness);

                // Every point has its own heat. The light grows much faster than the heat and burns out as on film.
                half  glow = heat + crease * _CreaseHeat + (facing - 0.6) * _CoreHeat + input.facet * _FacetHeat
                           + (0.6 - noise.r + (noise.g - 0.4) * 0.35) * _DetailHeat
                           + (noise.a - 0.5) * saturate(1.4 - heat) * _PatchHeat;
                glow       = max(glow, 0.0) * saturate(heat * 4.0 + 1.0);
                half3 tint = lerp(_CoolTint.rgb, _HotTint.rgb, saturate(glow * glow));
                half3 fire = 1.0 - exp(-tint * (_Brightness * saturate(heat + 0.3) * glow * glow * glow));
                // Only hot and thick fire turns yellow and white. Yellow behind smoke would look green.
                fire      *= lerp(_CoolPeak.rgb, 1.0, min(alpha, saturate(heat * 1.7 - 0.2)));

                // Sun and fire light the smoke, the fire from the side the lump comes from. Smoke has no facets.
                Light mainLight = GetMainLight();
                half3 normal    = SafeNormalize(lerp(smoothNormal, flatNormal,
                                                     _Facets * saturate(heat * 2.0 + 0.6)));
                half  sun       = saturate(dot(normal, mainLight.direction) * 0.75 + 0.25);
                half  fromFire  = saturate(0.35 - 0.65 * dot(normal, input.outwards)) * saturate(heat + 0.35);
                half  shade     = lerp(1.0, 0.3, crease) * (0.35 + 0.65 * noise.r);
                half3 light     = (mainLight.color * sun + SampleSH(normal) + _FillLight.rgb) * shade
                                + _FireLight.rgb * fromFire;
                half3 smoke     = lerp(_SmokeColor.rgb, _SootColor.rgb, saturate(heat * 3.0 + 0.6)) * light;

                half  hot = saturate(glow * 1.5);
                return half4((smoke * (1.0 - hot) + fire) * alpha, alpha * lerp(1.0, _FlameOpacity, hot));
            }
            ENDHLSL
        }
    }
}
