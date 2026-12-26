// The faint glow around a coin. It faces the camera, lies behind the coin and follows its outline, so it gets narrow
// when the coin shows its side. It only adds light to what lies behind it.
//
// It sits at the same place as the model of the coin and turns with it, the hole of the coin looks along z. The mesh
// only brings the corners in uv, from 0 to 1. Its positions are not used, they make its bounds as large as the glow.
Shader "ANIMO/CoinGlow"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.77, 0.45, 1)
        _Strength ("Strength", Range(0, 0.3)) = 0.05
        _Reach ("How far it reaches", Range(0.1, 0.6)) = 0.6
        _Radius ("Radius of the Coin", Float) = 0.65
        _HalfThickness ("Half of its Thickness", Float) = 0.25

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

            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Space.hlsl"

            // Not in UnityPerMaterial like everywhere else. That keeps the SRP Batcher away, so Unity instances the
            // material and draws the glow of all coins at once.
            half4 _Color;
            half  _Strength;
            float _Reach;
            float _Radius;
            float _HalfThickness;
            float _Curvature;

            struct Attributes
            {
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 place      : TEXCOORD0; // in units, the first one along the axis of the hole
                float2 outline    : TEXCOORD1; // how far the coin itself reaches there
                half   strength   : TEXCOORD2; // the haze swallows some of it
            };

            Varyings Vertex(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output;

                // Bends with the world, see BendWorld.shader.
                float3 centerWS = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                float  depth    = centerWS.z - _WorldSpaceCameraPos.z;
                centerWS.y     -= depth * depth * _Curvature;

                output.strength = _Strength * (1.0 - GetHaze(centerWS - _WorldSpaceCameraPos, 0.0).a);

                float3 center = TransformWorldToView(centerWS);
                float3 view   = -normalize(center);
                float3 right  = normalize(float3(view.z, 0.0, -view.x));
                float3 up     = cross(view, right);

                // Seen from the side, the coin is only as wide as it is thick.
                float3 axis   = mul((float3x3)UNITY_MATRIX_MV, float3(0.0, 0.0, 1.0));
                float  scale  = length(axis);
                float2 across = float2(dot(right, axis), dot(up, axis)) / max(scale, 0.0001);
                float  side   = length(across);
                across        = side > 0.001 ? across / side : float2(1.0, 0.0);
                float  width  = _Radius * sqrt(saturate(1.0 - side * side)) + _HalfThickness * side;

                output.outline = float2(width, _Radius);
                output.place   = (input.uv * 2.0 - 1.0) * (output.outline + _Reach);
                float2 offset  = (output.place.x * across + output.place.y * float2(-across.y, across.x)) * scale;
                float3 corner  = center + right * offset.x + up * offset.y;

                // Moved back along the line of sight, it stays where it is in the picture, but the coin covers it.
                output.positionCS = TransformWViewToHClip(corner * (1.0 + _Radius * 1.2 * scale / length(corner)));
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // 1 at the outline of the coin. Outwards it fades until the glow ends, inwards it leaves the hole dark.
                float inside = length(input.place / input.outline);
                float beyond = length(input.place) * (1.0 - 1.0 / max(inside, 0.001));
                half  glow   = inside < 1.0 ? inside : saturate(1.0 - beyond / _Reach);
                return half4(_Color.rgb * (input.strength * glow * glow * glow), 1.0);
            }
            ENDHLSL
        }
    }
}
