// The light around the sphere of the spaceport: the far side of a larger sphere, brightest around the one inside,
// fading before its own outline. So it lies behind everything that stands around the sphere and only adds light to
// the sky.
Shader "ANIMO/PowerGlow"
{
    Properties
    {
        _Color ("Color", Color) = (0.06, 0.4, 1, 1)
        _Strength ("Strength", Range(0, 2)) = 0.34
        _Falloff ("Falloff", Range(1, 12)) = 6
        _Inside ("Where the Sphere inside ends", Range(0.5, 1)) = 0.82
        _Breath ("How much it breathes", Range(0, 0.5)) = 0.12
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

            Blend One One
            ZWrite Off
            Cull Front

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half  _Strength;
                half  _Falloff;
                half  _Inside;
                half  _Breath;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 view       : TEXCOORD0; // to the camera
                half3  normalWS   : TEXCOORD1;
                half   strength   : TEXCOORD2;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 position   = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(position);
                output.view       = _WorldSpaceCameraPos - position;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);

                // In step with the sphere, see PowerCore.shader.
                output.strength   = _Strength * (1.0 + _Breath * sin(_Time.y * 1.7) * (0.6 + 0.4 * sin(_Time.y * 0.9)));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half facing = saturate(-dot(normalize(input.normalWS), SafeNormalize(input.view)) / _Inside);
                return half4(_Color.rgb * (pow(facing, _Falloff) * input.strength), 1.0);
            }
            ENDHLSL
        }
    }
}
