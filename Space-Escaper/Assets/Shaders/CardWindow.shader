// The window of a data card (a collectible): a look into deep space, in which a planet floats as a hologram. The card
// itself is flat. The window marks in the stencil where one sees it, its planet is only drawn there (_WindowTest in
// Ship.shader), and then the foil on it (CardFoil.shader). So the planet can turn in all its depth and still never
// leaves its card. The mark is the bit 64. The masks of the UI count from 1 upwards and never get there.
//
// The mesh brings:
//   normal  the side of the card
//   uv0     where on the window a point is, from the middle of the planet, seen from its side
//   color   the light of the planet in rgb, in a how close the border is
Shader "ANIMO/CardWindow"
{
    Properties
    {
        _Light ("Light around the Planet", Range(0, 1)) = 0.5
        _Border ("Light along the Border", Range(0, 1)) = 0.35
        _Rings ("Rings of the Projector", Range(0, 1)) = 0.35
        _Stars ("Stars", Range(0, 2)) = 1
        _Depth ("How far away the Stars seem", Range(0, 1)) = 0.45

        [Header(World)]
        _Behind ("How far the Planet reaches behind the Card", Range(0, 2)) = 0.75
        _Curvature ("Curvature", Float) = 0.001
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry+2" // after the coins, so that one in front of the card hides the window first
        }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }

            Stencil
            {
                Ref 64
                WriteMask 64
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Space.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Behind;
                float _Curvature;
                float _Depth;
                half  _Light;
                half  _Border;
                half  _Rings;
                half  _Stars;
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
                float4 positionCS    : SV_POSITION;
                float2 place         : TEXCOORD0;
                float3 view          : TEXCOORD1; // to the camera: to the right of the card, up and out of it
                centroid half4 color : TEXCOORD2;
                centroid half4 haze  : TEXCOORD3;
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 position = TransformObjectToWorld(input.positionOS);
                float3 view     = _WorldSpaceCameraPos - position;
                float3 viewOS   = TransformWorldToObjectDir(view, false);
                output.view     = float3(dot(viewOS, cross(input.normalOS, float3(0.0, 1.0, 0.0))), viewOS.y,
                                         dot(viewOS, input.normalOS));
                position.y     -= GetBend(position, _Curvature);

                // Its depth is the one behind the planet, so the planet never sinks into its own card.
                float3 center       = TransformObjectToWorld(float3(0.0, 0.0, 0.0));
                center.y           -= GetBend(center, _Curvature);
                float4 behind       = TransformWViewToHClip(float3(0.0, 0.0, TransformWorldToView(center).z - _Behind));
                output.positionCS   = TransformWorldToHClip(position);
                output.positionCS.z = behind.z / behind.w * output.positionCS.w;

                output.place = input.place;
                output.color = half4(input.color.rgb * input.color.rgb, input.color.a);
                output.haze  = GetHaze(position - _WorldSpaceCameraPos, 0.0);
                return output;
            }

            // Points of light in some of the squares of a grid.
            half GetStars(float2 place)
            {
                float2 cell   = floor(place);
                float3 random = frac(sin(float3(dot(cell, float2(12.99, 78.23)), dot(cell, float2(39.35, 11.14)),
                                                dot(cell, float2(73.16, 52.24)))) * 437.58);
                float2 offset = place - cell - 0.25 - 0.5 * random.xy;
                float  size   = 0.02 + 0.09 * random.z * random.z;
                return saturate(1.0 - length(offset) / size) * step(0.45, random.z);
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                // What lies further back moves along as the card turns.
                float2 slide = input.view.xy / max(input.view.z, 0.35 * length(input.view)) * _Depth;
                float2 back  = input.place - slide;
                float  far   = length(input.place - 0.3 * slide);

                // Thin circles around the planet, as wide as at least one pixel.
                float ring  = length(input.place - 0.5 * slide) * 6.5;
                float width = max(fwidth(ring), 0.045);
                half  rings = saturate(1.5 - abs(frac(ring) - 0.5) / width) * saturate(0.045 / width + 0.3);

                half  border = input.color.a * input.color.a;
                half3 color  = input.color.rgb * (_Light * exp2(-5.5 * far) * 1.6 + 0.012 + _Border * border * border
                                                  + 0.16 * _Rings * rings * saturate(1.15 - far))
                             + (GetStars(back * 5.5) + 0.6 * GetStars(back * 9.0 + 31.0 - slide * 4.0)) * _Stars;
                return half4(color * (1.0 - input.haze.a) + input.haze.rgb, 1.0);
            }
            ENDHLSL
        }
    }
}
