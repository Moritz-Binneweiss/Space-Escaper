// Space around the game: a deep blue glow where the track vanishes, faint clouds, stars and a planet. For the Skybox of
// the cameras. The color of the glow is the fog color of the scene, see Space.hlsl.
// It takes over a hundred instructions per pixel, so SkyPicture.cs paints it only once wherever the camera rests.
// The noise has billows in r, scratches in b and slow clouds in a.
Shader "ANIMO/Sky"
{
    Properties
    {
        _Glow ("Glow", Range(0, 2)) = 1

        [Header(Clouds)]
        [NoScaleOffset] _Noise ("Noise", 2D) = "gray" {}
        _CloudScale ("Repeats of the Noise", Range(0.05, 1)) = 0.3
        _CloudColor ("Clouds", Color) = (0.17, 0.12, 0.3, 1)
        _OtherCloudColor ("Other Clouds", Color) = (0.07, 0.2, 0.28, 1)

        [Header(Stars)]
        _StarDensity ("Density", Range(5, 80)) = 34
        _StarSize ("Size", Range(0.5, 4)) = 1.3
        _StarLight ("Brightness", Range(0, 2)) = 1

        [Header(Planet)]
        _PlanetPlace ("Right, up, radius, tilt (degrees)", Vector) = (11, 4, 2.7, -28)
        _PlanetColor ("Planet", Color) = (0.38, 0.52, 0.72, 1)
        _BandColor ("Darker Bands", Color) = (0.26, 0.38, 0.58, 1)
        _RingColor ("Ring", Color) = (0.6, 0.69, 0.82, 1)
        _PlanetHaze ("Haze in front of it", Range(0, 1)) = 0.62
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
            Name "Sky"

            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex   Vertex
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Space.hlsl"

            TEXTURE2D(_Noise);
            SAMPLER(sampler_Noise);

            CBUFFER_START(UnityPerMaterial)
                half4  _CloudColor;
                half4  _OtherCloudColor;
                half4  _PlanetColor;
                half4  _BandColor;
                half4  _RingColor;
                float4 _PlanetPlace;
                float  _CloudScale;
                float  _StarDensity;
                float  _StarSize;
                half   _StarLight;
                half   _Glow;
                half   _PlanetHaze;
            CBUFFER_END

            // Only set while SkyPicture.cs paints, where the values of a camera are missing: how large a pixel is on
            // the flat pictures below, and where the sun is. Both are 0 when a camera draws the sky.
            float  _PicturePixel;
            float3 _PictureSun;

            // Stars and clouds lie on two flat pictures: one as the camera sees it in the run, one as in the main menu.
            // So they are round and spread evenly in both.
            static const float3 k_RunView   = float3(0.0, -0.342, 0.940);
            static const float3 k_RunUp     = float3(0.0, 0.940, 0.342);
            static const float3 k_RunRight  = float3(1.0, 0.0, 0.0);
            static const float3 k_MenuView  = float3(-0.900, -0.316, -0.300);
            static const float3 k_MenuUp    = float3(-0.300, 0.949, -0.100);
            static const float3 k_MenuRight = float3(-0.316, 0.0, 0.949);

            // The ring is tilted this far to the camera.
            static const float k_RingSine   = 0.30;
            static const float k_RingCosine = 0.954;

            struct Attributes
            {
                float3 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS           : SV_POSITION;
                float3 direction            : TEXCOORD0;
                float3 inRun                : TEXCOORD1; // where on the picture of the run, its distance in z
                float3 inMenu               : TEXCOORD2;
                float3 planet               : TEXCOORD3; // the same for the planet, its radius is 1
                nointerpolation half3 toSun : TEXCOORD4; // seen from the planet, z looks to the camera
                nointerpolation float pixel : TEXCOORD5; // how large a pixel is on the flat pictures
            };

            Varyings Vertex(Attributes input)
            {
                Varyings output;
                float3 direction  = mul((float3x3)GetObjectToWorldMatrix(), input.positionOS);
                output.positionCS = TransformObjectToHClip(input.positionOS);
                output.direction  = direction;
                output.inRun      = float3(dot(direction, k_RunRight), dot(direction, k_RunUp),
                                           dot(direction, k_RunView));
                output.inMenu     = float3(dot(direction, k_MenuRight), dot(direction, k_MenuUp),
                                           dot(direction, k_MenuView));

                float4 angles = radians(_PlanetPlace);
                float4 s      = sin(angles);
                float4 c      = cos(angles);
                float3 ahead  = float3(s.x * c.y, s.y, c.x * c.y);
                float3 side   = float3(c.x, 0.0, -s.x);
                float3 top    = cross(ahead, side);
                float3 right  = side * c.w + top * s.w;
                float3 up     = top * c.w - side * s.w;
                output.planet = float3(dot(direction, right), dot(direction, up), dot(direction, ahead) * s.z / c.z);

                bool   isPicture = _PicturePixel > 0.0;
                float3 sun       = isPicture ? _PictureSun : _MainLightPosition.xyz;
                output.toSun     = half3(dot(sun, right), dot(sun, up), -dot(sun, ahead));
                output.pixel     = isPicture ? _PicturePixel : 2.0 / (abs(UNITY_MATRIX_P._m11) * _ScreenParams.y);
                return output;
            }

            // One star in every second cell of a grid, most of them small and dim, a few bright with a soft halo.
            half3 GetStars(float2 place, float pixel)
            {
                float2 grid   = place * _StarDensity;
                uint2  cell   = uint2(int2(floor(grid)) + 4096);
                uint   hash   = (cell.x * 1597334677u) ^ (cell.y * 3812015801u);
                hash          = (hash ^ (hash >> 15)) * 2246822519u;
                hash         ^= hash >> 13;
                float4 random = float4((hash >> uint4(0, 8, 16, 24)) & 255u) / 255.0;
                UNITY_BRANCH
                if (random.w > 0.5)
                {
                    return 0.0;
                }

                float  bright = random.z * random.z * random.z;
                bright        = bright * bright * bright;

                float2 middle   = lerp(0.08 + 0.2 * bright, 0.92 - 0.2 * bright, random.xy);
                float  distance = length(frac(grid) - middle) / _StarDensity;
                float  radius   = max(_StarSize * (0.0005 + 0.0008 * bright), 0.6 * pixel);
                half   disc     = saturate((radius - distance) / pixel + 0.5);
                disc           *= 0.12 + 0.88 * bright + 0.25 * random.z;
                half   halo     = saturate(1.0 - distance / 0.0075);
                half3  tint     = random.x + random.y < 0.6 ? half3(1.0, 0.82, 0.62) : half3(0.78, 0.88, 1.0);
                half3  shine    = half3(0.21, 0.39, 1.0) * (halo * halo * halo * bright * 0.3);
                return (tint * disc + shine) * _StarLight;
            }

            // A calm planet with bands and a ring, lit by the sun of the scene. How much it covers is in a.
            half4 GetPlanet(float2 place, half3 toSun, float pixel)
            {
                float radius   = length(place);
                half3 normal   = half3(place, sqrt(saturate(1.0 - radius * radius)));
                half  body     = saturate((1.0 - radius) / pixel + 0.5);
                half  latitude = normal.y * k_RingCosine + normal.z * k_RingSine;
                float2 stripe  = float2(normal.x * 0.03, latitude * 0.6);
                half  bands    = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, stripe, 0).a;
                half  day      = saturate(dot(normal, toSun) * 1.15 + 0.1);
                half  outline  = 1.0 - normal.z;
                half3 color    = lerp(_BandColor.rgb, _PlanetColor.rgb, smoothstep(0.42, 0.62, bands)) * (day * day);
                color         += _PlanetColor.rgb * (outline * outline * outline * day * 0.6);

                // The ring lies flat around it, its lower half in front. The planet throws its shadow on it.
                float2 onRing = float2(place.x, place.y / k_RingSine);
                float  from   = length(onRing);
                half   ring   = smoothstep(1.40, 1.47, from) * smoothstep(1.98, 1.92, from);
                ring         *= smoothstep(0.012, 0.035, abs(from - 1.68)) * (from < 1.68 ? 0.85 : 0.55);
                ring         *= place.y < 0.0 ? 1.0 : 1.0 - body;
                float  along  = dot(float3(place, -onRing.y * k_RingCosine), toSun);
                half   shadow = along < 0.0 ? saturate((1.0 - from * from + along * along) * 6.0) : 0.0;
                color         = lerp(color * body, _RingColor.rgb * (0.6 - 0.52 * shadow), ring);
                return half4(color, max(body, ring));
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                float  pixel  = input.pixel;
                bool   isRun  = abs(input.inRun.z) > abs(input.inMenu.z);
                float2 place  = isRun ? input.inRun.xy / input.inRun.z : input.inMenu.xy / input.inMenu.z + 7.3;

                float  glow   = GetGlow(normalize(input.direction));
                half4  noise  = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, place * _CloudScale, 0);
                half4  far    = SAMPLE_TEXTURE2D_LOD(_Noise, sampler_Noise, place.yx * _CloudScale * 0.6 + 0.31, 0);
                half3  clouds = _CloudColor.rgb * smoothstep(0.5, 0.9, noise.a * 0.6 + far.a * 0.5)
                              + _OtherCloudColor.rgb * smoothstep(0.5, 0.9, 1.05 - noise.a * 0.5 - far.a * 0.5);

                // Where it glows, clouds and stars fade.
                half   dark   = saturate(1.0 - glow * 2.0);
                float3 haze   = unity_FogColor.rgb * (glow * _Glow) + k_Darkness;
                float3 color  = haze + (clouds * 0.08 + GetStars(place, pixel)) * dark;

                float2 toPlanet = input.planet.xy / input.planet.z;
                if (input.planet.z > 0.0 && dot(toPlanet, toPlanet) < 4.0)
                {
                    half4 planet = GetPlanet(toPlanet, input.toSun, pixel / tan(radians(_PlanetPlace.z)));
                    color        = lerp(color, lerp(planet.rgb, haze, _PlanetHaze), planet.a);
                }

                // Half a step of noise in every pixel, without it the dark glow shows rings on 8 bits.
                float grain = frac(52.9829189 * frac(dot(input.positionCS.xy, float2(0.06711056, 0.00583715)))) - 0.5;
                color       = sqrt(color) + grain / 255.0;
                return half4(color * color, 1.0);
            }
            ENDHLSL
        }
    }
}
