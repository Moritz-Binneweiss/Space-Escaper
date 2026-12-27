// The sphere on top of the spaceport, the source of its energy: bright in its middle and deep blue at its outline, with
// clouds and threads of light that wander around it. It shines by itself, no light changes it.
//
// The mesh is a sphere around its own middle. The noise has billows in r and slow clouds in a.
Shader "ANIMO/PowerCore"
{
    Properties
    {
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _NoiseScale ("Noise per Unit", Range(0.01, 0.5)) = 0.055
        _Speed ("Speed of the Clouds", Range(0, 0.2)) = 0.022

        [Header(Color)]
        _Core ("Middle", Color) = (0.7, 0.95, 1, 1)
        _Color ("Energy", Color) = (0.05, 0.5, 1, 1)
        _Edge ("Outline", Color) = (0.01, 0.13, 0.5, 1)
        _Depth ("Size of the Middle", Range(0.5, 8)) = 3.4
        _Clouds ("Clouds", Range(0, 2)) = 0.8
        _Threads ("Threads of Light", Range(0, 2)) = 0.7
        _Facets ("Facets", Range(0, 1)) = 0.25
        _Glow ("Brightness", Range(0, 3)) = 1
        _Breath ("How much it breathes", Range(0, 0.5)) = 0.08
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
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4 _Core;
                half4 _Color;
                half4 _Edge;
                float _NoiseScale;
                float _Speed;
                half  _Depth;
                half  _Clouds;
                half  _Threads;
                half  _Facets;
                half  _Glow;
                half  _Breath;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS       : SV_POSITION;
                float3 place            : TEXCOORD0;
                float3 view             : TEXCOORD1; // to the camera
                centroid half3 normalWS : TEXCOORD2;
                half   breath           : TEXCOORD3;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 position   = TransformObjectToWorld(input.positionOS);
                output.positionCS = TransformWorldToHClip(position);
                output.place      = input.positionOS * _NoiseScale;
                output.view       = _WorldSpaceCameraPos - position;
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.breath     = 1.0 + _Breath * sin(_Time.y * 1.7) * (0.6 + 0.4 * sin(_Time.y * 0.9));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                half3 normal = normalize(input.normalWS);
                half3 view   = SafeNormalize(input.view);

                // The flat side of the triangle, always turned to the camera (see Asteroid.shader).
                half3 flat   = normalize(cross(ddx(input.view), ddy(input.view)));
                flat         = IsFinite(dot(flat, flat)) ? flat : normal;
                flat        *= dot(flat, view) < 0.0 ? -1.0 : 1.0;
                half  facing = lerp(saturate(dot(normal, view)), saturate(dot(flat, view)), _Facets);

                // Two layers of the noise from the sides wander against each other.
                float2 drift = float2(_Time.y * _Speed, _Time.y * _Speed * 0.35);
                half4  a     = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place.xy + drift);
                half4  b     = SAMPLE_TEXTURE2D(_Noise, sampler_Noise, input.place.zy * 1.3 - drift);
                half   cloud = (a.a + b.a) * 0.5;
                half   ridge = 1.0 - abs(a.r + b.r - 1.0) * 2.6;
                half   thread = saturate(ridge);
                thread       *= thread * thread;

                half  middle = pow(abs(facing), _Depth) + (cloud - 0.5) * _Clouds * facing;
                half3 color  = lerp(_Edge.rgb, _Color.rgb, saturate(facing * 1.5 + (cloud - 0.5) * _Clouds));
                color        = lerp(color, _Core.rgb, saturate(middle));
                color       += _Core.rgb * (thread * _Threads * (0.25 + 0.5 * facing));
                return half4(color * (_Glow * input.breath), 1.0);
            }
            ENDHLSL
        }
    }
}
