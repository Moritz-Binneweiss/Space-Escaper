// The flat panes of a box, around something that would not live in space: the Yucao, a collectible. They only add light
// to what lies behind them: a bit of color, more of it along the border, bands that glide over the pane as it turns,
// and the flash when the sun hits it. So what is inside stays clear.
//
// The mesh brings, for the side towards the camera, the only one that is drawn:
//   uv0     where on the pane a point is, from its middle
//   color   in r how close the border is
Shader "ANIMO/Glass"
{
    Properties
    {
        _Tint ("Color of the Glass", Color) = (0.2, 0.31, 0.34, 1)
        _Border ("Light along the Border", Range(0, 4)) = 1.6
        _Bands ("Mirrored Bands", Range(0, 4)) = 1.2
        _Turn ("How fast they glide", Range(0, 4)) = 1.1
        _Side ("Light from the Side", Range(0, 8)) = 4
        _Shine ("Shine of the Sun", Range(0, 2)) = 0.5
        _Sharpness ("Sharpness of the Shine", Range(4, 256)) = 60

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

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Space.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
                float _Curvature;
                float _Turn;
                float _Sharpness;
                half  _Border;
                half  _Bands;
                half  _Side;
                half  _Shine;
            CBUFFER_END

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 place      : TEXCOORD0;
                half4  color      : COLOR;
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4 positionCS       : SV_POSITION;
                float2 place            : TEXCOORD0;
                float3 view             : TEXCOORD1; // to the camera: to the right of the pane, up and out of it
                float3 viewWS           : TEXCOORD2;
                centroid half3 normalWS : TEXCOORD3;
                centroid half2 border   : TEXCOORD4; // how close the border is, y: what the haze leaves of the light
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 position = TransformObjectToWorld(input.positionOS);
                output.viewWS   = _WorldSpaceCameraPos - position;
                float3 viewOS   = TransformWorldToObjectDir(output.viewWS, false);
                output.view     = float3(dot(viewOS, cross(input.normalOS, float3(0.0, 1.0, 0.0))), viewOS.y,
                                         dot(viewOS, input.normalOS));
                position.y     -= GetBend(position, _Curvature);

                output.positionCS = TransformWorldToHClip(position);
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                output.place      = input.place;
                output.border     = half2(input.color.r, 1.0 - GetHaze(position - _WorldSpaceCameraPos, 0.0).a);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 view = normalize(input.view);

                // A wide band and a narrow one next to it, with clear edges as in a drawing.
                float along = 0.42 * (dot(input.place, float2(0.8, 0.6)) + (view.x + 0.5 * view.y) * _Turn) + 0.2;
                float soft  = fwidth(along) + 0.003;
                float2 off  = abs(frac(along) - float2(0.42, 0.60)) - float2(0.085, 0.022);
                half2 band  = saturate(0.5 - off / soft);

                Light  mainLight = GetMainLight();
                float3 halfway   = normalize(mainLight.direction + normalize(input.viewWS));
                half   glint     = pow(saturate(dot(normalize(input.normalWS), halfway)), _Sharpness) * _Shine;
                half   side      = 1.0 - saturate(view.z);

                half  light = 0.22 + input.border.x * input.border.x * _Border * 0.3 + (band.x + band.y) * _Bands * 0.16
                            + side * side * side * _Side * 0.2;
                half3 color = _Tint.rgb * light + mainLight.color * glint;
                return half4(color * input.border.y, 1.0);
            }
            ENDHLSL
        }
    }
}
