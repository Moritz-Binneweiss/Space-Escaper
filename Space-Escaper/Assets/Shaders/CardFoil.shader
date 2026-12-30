// The foil on the window of a data card (a collectible), over the planet in it: a band in the colors of the rainbow
// that runs across the card as it turns, fine lines, and the flash when the sun hits it. It only adds light and only
// where its window is (see CardWindow.shader), it uses the same mesh.
Shader "ANIMO/CardFoil"
{
    Properties
    {
        _Strength ("Strength of the Rainbow", Range(0, 1)) = 0.17
        _Colorful ("How colorful it is", Range(0, 1)) = 0.8
        _Wide ("How wide the Band is", Range(0.05, 1)) = 0.4
        _Turn ("How fast it runs as the Card turns", Range(0, 4)) = 1.4
        _Lines ("Fine Lines", Range(0, 0.3)) = 0.028
        _Edge ("Light from the Side", Range(0, 1)) = 0.35
        _Shine ("Shine of the Sun", Range(0, 2)) = 0.5
        _Sharpness ("Sharpness of the Shine", Range(4, 256)) = 40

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
            ZTest Always // the planet is in front of it, and the stencil already knows what covers the card

            Stencil
            {
                Ref 64
                ReadMask 64
                Comp Equal
            }

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Space.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Curvature;
                float _Turn;
                float _Sharpness;
                half  _Strength;
                half  _Colorful;
                half  _Wide;
                half  _Lines;
                half  _Edge;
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
                float3 view             : TEXCOORD1; // to the camera: to the right of the card, up and out of it
                float3 viewWS           : TEXCOORD2;
                centroid half3 normalWS : TEXCOORD3;
                centroid half4 color    : TEXCOORD4; // in a: the haze swallows some of it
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
                output.color      = half4(input.color.rgb * input.color.rgb,
                                          1.0 - GetHaze(position - _WorldSpaceCameraPos, 0.0).a);
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float3 view  = normalize(input.view);
                float  along = dot(input.place, float2(0.45, 0.9)) + (view.x + 0.6 * view.y) * _Turn;

                // The band, softer to both sides, and its colors.
                half  band    = saturate(1.0 - abs(frac(along * 0.5) * 2.0 - 1.0) / _Wide);
                half3 rainbow = saturate(abs(frac(along * 1.1 + float3(0.0, 0.667, 0.333)) * 6.0 - 3.0) - 1.0);
                rainbow       = lerp(half3(0.6, 0.6, 0.6), rainbow, _Colorful);

                // Lines that vanish before they get finer than the pixels.
                float level = input.place.y * 34.0;
                half  thin  = saturate(1.0 - 2.0 * fwidth(level));
                half  lines = step(0.5, frac(level)) * thin * _Lines;

                Light  mainLight = GetMainLight();
                float3 halfway   = normalize(mainLight.direction + normalize(input.viewWS));
                half   glint     = pow(saturate(dot(normalize(input.normalWS), halfway)), _Sharpness) * _Shine;
                half   side      = 1.0 - saturate(view.z);

                half3 color = rainbow * (band * band * (3.0 - 2.0 * band) * _Strength)
                            + input.color.rgb * (lines + side * side * side * _Edge) + mainLight.color * glint;
                return half4(color * input.color.a, 1.0);
            }
            ENDHLSL
        }
    }
}
