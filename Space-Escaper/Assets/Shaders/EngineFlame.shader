// The fire of an engine: an orange flame, a yellow one inside of it and an almost white core, all of them soft towards
// their outline and torn into tongues at the tip, with a soft glow around them. They flicker, streaks and bulges run
// backwards through them. One mesh draws it all, its parts lie in it from back to front.
//
// The mesh points to +Z, the nozzle is at its origin. It brings:
//   uv      around the flame in x and along it in y, from the nozzle to the tip. The glow has its corners there
//   color   which part it is: red the outer flame, green the middle, blue the core and black the glow.
//           A random number in a
// The noise has flames in g and slow clouds in a.
Shader "ANIMO/EngineFlame"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}

        [Header(Colors)]
        _OuterColor ("Outer Flame", Color) = (1, 0.416, 0.118, 1)
        _MiddleColor ("Middle", Color) = (1, 0.706, 0.235, 1)
        _CoreColor ("Core", Color) = (1, 0.953, 0.784, 1)
        _GlowColor ("Glow", Color) = (1, 0.541, 0.227, 1)

        [Header(Flame)]
        _Outline ("Soft Outline", Range(0.05, 1)) = 0.35
        _Redder ("Redder towards the Outline", Range(0, 1)) = 0.45
        _Facets ("Between Facets", Range(0, 1)) = 0.25
        _Streaks ("Streaks", Range(0, 2)) = 0.8
        _Tongues ("Torn Tip", Range(0, 2)) = 0.8
        _Flicker ("Flicker", Range(0, 0.5)) = 0.1
        _Speed ("Speed", Range(0, 6)) = 2.2

        [Header(Glow)]
        _GlowStrength ("Strength", Range(0, 2)) = 0.36
        _GlowFalloff ("Falloff", Range(1, 8)) = 3
        _GlowPlace ("Distance behind the Nozzle", Float) = 1.25
        _GlowWidth ("Half Width", Float) = 0.72
        _GlowLength ("Half Length", Float) = 1.5
        _GlowAhead ("Ahead of the Ship", Range(0, 0.3)) = 0.15
        _GlowStraight ("Straight Part of a Band", Range(0, 0.9)) = 0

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

            Blend One OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _OuterColor;
                half4 _MiddleColor;
                half4 _CoreColor;
                half4 _GlowColor;
                half  _Outline;
                half  _Redder;
                half  _Facets;
                half  _Streaks;
                half  _Tongues;
                half  _Flicker;
                float _Speed;
                half  _GlowStrength;
                half  _GlowFalloff;
                float _GlowPlace;
                float _GlowWidth;
                float _GlowLength;
                float _GlowAhead;
                float _GlowStraight;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                half4  color      : COLOR;
                float2 uv         : TEXCOORD0;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS          : SV_POSITION;
                float2 flow                : TEXCOORD0;
                centroid half2 place       : TEXCOORD1; // along the flame, on the glow its corners
                centroid half3 normalWS    : TEXCOORD2;
                centroid half3 viewWS      : TEXCOORD3;
                centroid half4 color       : TEXCOORD4; // the share of the flame in a, the rest is glow
                nointerpolation half facet : TEXCOORD5;
            };

            // The glow is a ball of light, stretched along the flame. This is the corner of the quad that shows it.
            float3 GetGlowCorner(float2 corner)
            {
                float3 middle = TransformObjectToWorld(float3(0.0, 0.0, _GlowPlace));
                float3 view   = SafeNormalize(_WorldSpaceCameraPos - middle);

                // A single flame looks the same from all sides, a band leans with the ship.
                bool   isBand = _GlowStraight > 0.0;
                float3 band   = TransformObjectToWorldDir(float3(1.0, 0.0, 0.0));
                float3 side   = SafeNormalize(isBand ? band - view * dot(band, view)
                                                     : cross(TransformObjectToWorldDir(float3(0.0, 0.0, 1.0)), view));
                float3 along  = cross(view, side);
                float3 size   = float3(_GlowWidth, isBand ? _GlowLength : _GlowWidth, _GlowLength);
                float3x3 toWorld = (float3x3)GetObjectToWorldMatrix();
                return middle + side * (corner.x * length(mul(side, toWorld) * size))
                              + along * (corner.y * length(mul(along, toWorld) * size));
            }

            Varyings Vertex(Attributes input)
            {
                Varyings output;

                // Two waves that never meet at the same place again, so the flicker does not repeat.
                float time    = _Time.y;
                float flicker = sin(time * 41.0) * 0.6 + sin(time * 67.0 + 1.7) * 0.4;
                float along   = input.uv.y;
                float bulge   = sin(along * 9.0 - time * 47.0 + input.color.b * 2.0) * along;
                float3 positionOS = input.positionOS;
                positionOS.xy    *= 1.0 + _Flicker * 0.8 * bulge;
                positionOS.z     *= 1.0 + _Flicker * flicker;
                positionOS.x     += _Flicker * 0.25 * along * along * sin(time * 29.0 - along * 5.0);

                bool   isGlow     = dot(input.color.rgb, 1.0) < 0.5;
                float3 positionWS = isGlow ? GetGlowCorner(input.uv * 2.0 - 1.0) : TransformObjectToWorld(positionOS);

                // Bends with the world, see BendWorld.shader.
                float depth   = positionWS.z - _WorldSpaceCameraPos.z;
                positionWS.y -= depth * depth * _Curvature;
                output.viewWS = _WorldSpaceCameraPos - positionWS;

                // The glow lies in front of the ship like light in the lens, it would cut into the hull. It keeps its
                // place on the screen, as every corner moves straight to the camera.
                positionWS   += isGlow ? output.viewWS * _GlowAhead : 0.0;

                half3 tint        = input.color.r * _OuterColor.rgb + input.color.g * _MiddleColor.rgb
                                  + input.color.b * _CoreColor.rgb;
                output.positionCS = TransformWorldToHClip(positionWS);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.flow       = float2(input.uv.x * 2.0, along * 0.5 - frac(time * _Speed));
                output.place      = isGlow ? input.uv * 2.0 - 1.0 : half2(along, 0.0);
                output.color      = isGlow ? half4(_GlowColor.rgb, 0.0) : half4(tint, 1.0);
                output.facet      = input.color.a - 0.5;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise  = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.flow);
                half  along  = input.place.x;
                half  facing = saturate(dot(normalize(input.normalWS), normalize(input.viewWS)));
                half  streak = (noise.g - 0.45) * _Streaks;

                // Fire gets redder where one looks through less of it.
                half  middle  = saturate(facing / _Outline);
                half  heat    = 1.0 - _Redder * (1.0 - middle) + streak * 0.5 + input.facet * _Facets;
                half3 flame   = input.color.rgb * half3(1.0, heat, heat * heat);
                half  torn    = saturate((1.0 - along + (streak - 0.1) * _Tongues * along) * 4.0);
                half  opacity = middle * middle * (3.0 - 2.0 * middle) * torn * saturate(along * 6.0 + 0.2);

                // The glow does too as it gets weaker, a dim orange would look brown.
                half2 reach = half2(max(abs(input.place.x) - _GlowStraight, 0.0) / (1.0 - _GlowStraight),
                                    input.place.y);
                half  near = saturate(1.0 - dot(reach, reach));
                half  dim  = pow(near, _GlowFalloff);
                half3 glow = input.color.rgb * lerp(input.color.rgb, 1.0, dim) * dim;

                half  isFlame = input.color.a;
                return half4(lerp(glow * _GlowStrength, flame * opacity, isFlame), opacity * isFlame);
            }
            ENDHLSL
        }
    }
}
