// Soft discs and streaks without a texture: flash, glow, sparks and embers of the explosion, the trail of an engine and
// the sparks and the dust of a collected coin. They add their light to what lies behind them, dust also hides it. The
// particle system brings the color, its alpha is the brightness, and behind the UV a random number for the glitter.
Shader "ANIMO/Glow"
{
    Properties
    {
        _Falloff ("Falloff", Range(1, 12)) = 2
        _Core ("Bright Core", Range(0, 20)) = 1
        [Toggle] _Tail ("Head and Tail", Float) = 0
        _Cover ("Hides what is behind it", Range(0, 1)) = 0
        _Glitter ("Glitter", Range(0, 8)) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth Test", Float) = 4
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
            ZTest [_ZTest]
            Cull Off

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half  _Falloff;
                half  _Core;
                half  _Tail;
                half  _Cover;
                half  _Glitter;
                float _ZTest;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4  color      : COLOR;
                float3 uv         : TEXCOORD0; // place on the disc, random number
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                half2  disc       : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;

                // Bends with the world, see BendWorld.shader.
                float3 positionWS = TransformObjectToWorld(input.positionOS);
                float  depth      = positionWS.z - _WorldSpaceCameraPos.z;
                positionWS.y     -= depth * depth * _Curvature;

                output.positionCS = TransformWorldToHClip(positionWS);
                output.color      = input.color;
                output.disc       = input.uv.xy * 2.0 - 1.0;

                // A flake flashes each time it tumbles into the sun, every one at a pace of its own.
                float turn        = sin(_Time.y * (9.0 + 14.0 * input.uv.z) + input.uv.z * 40.0);
                output.color.rgb *= 1.0 + _Glitter * pow(abs(turn), 10.0);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // A soft disc: a wide glow and a small, bright core.
                half near  = saturate(1.0 - dot(input.disc, input.disc));
                half disc  = pow(near, _Falloff) * 0.8 + pow(near, _Falloff * 4.0) * 0.2 * _Core;

                // A spark is brightest at its head and leaves a trail that gets thinner and fades.
                half along = input.disc.x * 0.5 + 0.5;
                half width = saturate(1.0 - abs(input.disc.y) / (0.15 + 0.85 * along));
                half spark = width * width * along * along * saturate((1.0 - along) * 12.0);
                half fade  = lerp(disc, spark, _Tail);

                // Fire turns redder where it gets weaker, otherwise the edge of an orange glow looks brown.
                half3 color = input.color.rgb * lerp(input.color.rgb, 1.0, saturate(fade));
                half  light = input.color.a * fade;
                return half4(color * light, light * _Cover);
            }
            ENDHLSL
        }
    }
}
