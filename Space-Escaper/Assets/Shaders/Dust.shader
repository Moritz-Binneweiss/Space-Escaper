// Dust in the light of the sun: soft clouds and rays that the noise splits into fine threads. The thinner the dust, the
// fewer of them are left. It hides what is behind it.
// The particle system brings the color, its alpha says how thick the dust is, and behind the UV a random number, so no
// two clouds look the same. The noise has billows in r, flames in g and slow clouds in a.
Shader "ANIMO/Dust"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseAlong ("Noise along the Flight", Range(0.02, 2)) = 0.35
        _NoiseAcross ("Noise across", Range(0.02, 2)) = 0.35
        _Threads ("Threads", Range(0, 6)) = 2.5
        _Falloff ("Soft Outline", Range(0.5, 6)) = 1.5
        _Ahead ("Thinner ahead", Range(0, 1)) = 0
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
            Cull Off

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                float _NoiseAlong;
                float _NoiseAcross;
                half  _Threads;
                half  _Falloff;
                half  _Ahead;
                float _Curvature;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4  color      : COLOR;
                float3 uv         : TEXCOORD0; // place on the cloud, random number
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4  color      : COLOR;
                half3  disc       : TEXCOORD0; // place on the cloud, how strong the noise has to be to show a thread
                float2 grain      : TEXCOORD1;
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
                output.disc       = half3(input.uv.xy * 2.0 - 1.0, 1.1 - 0.5 * sqrt(input.color.a));
                output.grain      = output.disc.xy * float2(_NoiseAlong, _NoiseAcross) + input.uv.z * float2(7.3, 13.1);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half4 noise   = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.grain);
                half  near    = saturate(1.0 - dot(input.disc.xy, input.disc.xy));
                half  threads = saturate((noise.g * 0.7 + noise.a * 0.7 - input.disc.z) * _Threads + 0.5);
                half  behind  = 1.0 - _Ahead * (input.disc.x * 0.5 + 0.5);
                half  alpha   = input.color.a * pow(near, _Falloff) * threads * behind;
                half3 color   = input.color.rgb * (0.55 + 0.7 * noise.r);
                return half4(color * alpha, alpha);
            }
            ENDHLSL
        }
    }
}
