// Shows the sky from the picture that SkyPicture.cs has painted of it with Sky.shader. For the Skybox of the cameras.
Shader "ANIMO/SkyPicture"
{
    Properties
    {
        [NoScaleOffset] _Picture ("Picture of the Sky", 2D) = "black" {}
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Background"
            "Queue" = "Background"
            "PreviewType" = "Skybox"
        }

        Pass
        {
            Name "SkyPicture"

            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Picture);
            SAMPLER(sampler_Picture);

            // From a direction in the world to its place on the picture, before the division by z.
            float4x4 _ToPicture;

            struct Attributes
            {
                float3 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 place      : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 direction  = mul((float3x3)GetObjectToWorldMatrix(), input.positionOS);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.place      = mul((float3x3)_ToPicture, direction);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float2 place = input.place.xy / input.place.z;
                return half4(SAMPLE_TEXTURE2D_LOD(_Picture, sampler_Picture, place, 0).rgb, 1.0);
            }
            ENDHLSL
        }
    }
}
