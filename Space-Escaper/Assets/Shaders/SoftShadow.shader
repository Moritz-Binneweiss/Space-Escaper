// A soft shadow that belongs to a thing, like the one of the platform on the floor of the hangar: it darkens what is
// already there. The mesh brings how dark it is in the red of its color.
Shader "ANIMO/SoftShadow"
{
    Properties
    {
        _Color ("In the Shadow", Color) = (0.1, 0.12, 0.18, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent-100"
        }

        Pass
        {
            Name "ForwardUnlit"
            Tags { "LightMode" = "UniversalForward" }
            Blend DstColor Zero
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                half4  color      : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half   shadow     : TEXCOORD0;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.shadow     = input.color.r;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return half4(lerp(half3(1.0, 1.0, 1.0), _Color.rgb, input.shadow), 1.0);
            }
            ENDHLSL
        }
    }
}
