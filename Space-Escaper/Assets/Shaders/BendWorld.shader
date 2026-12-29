// The models of 2020, which only the Classic Mode shows: a texture, the sun and the light around, no haze. With gloss they
// look like Unity's Standard shader of then, which the spaceport and the platform in the hangar had.
//
// A gray corner belongs to flat facets, which share it instead of having one each, and their direction comes out of the shape.
// Everywhere else the normal counts, also in meshes without colors, whether the graphics API makes them white or black.
Shader "ANIMO/BendWorld"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Curvature ("Curvature", Float) = 0.001
        [Header(Standard shader of 2020)]
        [Toggle(_GLOSS)] _Gloss ("Gloss", Float) = 0
        _Color ("Color", Color) = (1, 1, 1, 1)
        _Smoothness ("Smoothness", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Opaque"
            "Queue" = "Geometry"
        }
        LOD 200

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        // Single CBUFFER so the SRP Batcher can batch every material using this shader.
        CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float  _Curvature;
            float  _Gloss;
            half4  _Color;
            half   _Smoothness;
        CBUFFER_END

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);

        // Bends geometry downwards with the square of its distance from the camera
        // along Z. Same maths as the original Built-in surface shader vertex modifier:
        // build the offset as a world-space direction (w = 0), then rotate it back
        // into object space before adding it to the vertex.
        //
        // Must be applied in EVERY pass. If shadows or depth use the unbent position,
        // they no longer line up with the visible geometry - in the Built-in version
        // "addshadow" took care of this automatically.
        float3 BendObjectPosition(float3 positionOS)
        {
            float3 positionWS = TransformObjectToWorld(positionOS);
            float  depth      = positionWS.z - _WorldSpaceCameraPos.z;
            float3 offsetWS   = float3(0.0, depth * depth * -_Curvature, 0.0);

            return positionOS + mul((float3x3)GetWorldToObjectMatrix(), offsetWS);
        }
        ENDHLSL

        // -------------------------------------------------------------------
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   ForwardVertex
            #pragma fragment ForwardFragment

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _GLOSS

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
                half4  color      : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            // centroid: see Asteroid.shader.
            struct Varyings
            {
                float4          positionCS : SV_POSITION;
                centroid float2 uv         : TEXCOORD0;
                float3          positionWS : TEXCOORD1;
                centroid float3 normalWS   : TEXCOORD2;
                float4          shape      : TEXCOORD3; // the position from the camera before it bends, and the gray
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings ForwardVertex(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 bentOS = BendObjectPosition(input.positionOS);

                VertexPositionInputs positionInputs = GetVertexPositionInputs(bentOS);
                VertexNormalInputs   normalInputs   = GetVertexNormalInputs(input.normalOS);

                output.positionCS = positionInputs.positionCS;
                output.positionWS = positionInputs.positionWS;
                output.normalWS   = normalInputs.normalWS;
                output.uv         = TRANSFORM_TEX(input.uv, _MainTex);
                output.shape.xyz  = TransformObjectToWorld(input.positionOS) - _WorldSpaceCameraPos;
                output.shape.w    = input.color.r;

                return output;
            }

            // The direction of a flat facet, as if the world did not bend, like the normals of the mesh. Which way the derivatives
            // point depends on the graphics API, but what is visible looks to the camera, once the world has bent.
            float3 GetFacetNormal(float3 fromCamera)
            {
                float3 facet = cross(ddx(fromCamera), ddy(fromCamera));
                float3 view  = fromCamera;
                view.y      += view.z * view.z * _Curvature;
                return normalize(dot(facet, view) > 0.0 ? -facet : facet);
            }

            // The gloss of the sun as the Standard shader calculated it on phones, for anything but metal.
            half GetGloss(float3 positionWS, float3 normalWS, float3 lightWS)
            {
                float3 halfWS     = SafeNormalize(lightWS + GetWorldSpaceNormalizeViewDir(positionWS));
                float  normalHalf = saturate(dot(normalWS, halfWS));
                float  lightHalf  = saturate(dot(lightWS, halfWS));
                float  roughness  = (1.0 - _Smoothness) * (1.0 - _Smoothness);
                float  squared    = roughness * roughness;
                float  spread     = normalHalf * normalHalf * (squared - 1.0) + 1.00001;

                return kDielectricSpec.r * squared
                     / (max(0.1, lightHalf * lightHalf) * (4.0 * roughness + 2.0) * spread * spread);
            }

            half4 ForwardFragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                half4  albedo   = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
                float3 normalWS = normalize(input.normalWS);

                // Seen exactly from the side a facet has no direction, and this is not a number.
                bool   isFacet  = abs(input.shape.w - 0.5) < 0.25;
                float3 facetWS  = GetFacetNormal(input.shape.xyz);
                normalWS        = isFacet && IsFinite(dot(facetWS, facetWS)) ? facetWS : normalWS;

                // Forward+ resolves additional lights through a cluster grid and needs
                // these two fields; LIGHT_LOOP_BEGIN reads them off a local "inputData".
                InputData inputData = (InputData)0;
                inputData.positionWS             = input.positionWS;
                inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(input.positionCS);

                // Plain Lambert, matching the original "#pragma surface surf Lambert".
                float4 shadowCoord = TransformWorldToShadowCoord(input.positionWS);
                Light  mainLight   = GetMainLight(shadowCoord);

                half3 lighting = mainLight.color
                               * (mainLight.distanceAttenuation * mainLight.shadowAttenuation)
                               * saturate(dot(normalWS, mainLight.direction));

                #if defined(_GLOSS)
                    half3 gloss = lighting * GetGloss(input.positionWS, normalWS, mainLight.direction);
                    albedo.rgb *= _Color.rgb * kDielectricSpec.a;
                #else
                    half3 gloss = 0.0;
                #endif

                // Ambient / light probes - the surface shader's indirect diffuse term.
                lighting += SampleSH(normalWS);

                #if defined(_ADDITIONAL_LIGHTS)
                    uint lightCount = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(lightCount)
                        Light light = GetAdditionalLight(lightIndex, input.positionWS);
                        lighting += light.color
                                  * (light.distanceAttenuation * light.shadowAttenuation)
                                  * saturate(dot(normalWS, light.direction));
                    LIGHT_LOOP_END
                #endif

                return half4(albedo.rgb * lighting + gloss, albedo.a);
            }
            ENDHLSL
        }

        // -------------------------------------------------------------------
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }

            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex   ShadowVertex
            #pragma fragment ShadowFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"

            float3 _LightDirection;
            float3 _LightPosition;

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Varyings ShadowVertex(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);

                float3 bentOS     = BendObjectPosition(input.positionOS);
                float3 positionWS = TransformObjectToWorld(bentOS);
                float3 normalWS   = TransformObjectToWorldNormal(input.normalOS);

                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 lightDirectionWS = normalize(_LightPosition - positionWS);
                #else
                    float3 lightDirectionWS = _LightDirection;
                #endif

                float4 positionCS = TransformWorldToHClip(
                    ApplyShadowBias(positionWS, normalWS, lightDirectionWS));

                #if UNITY_REVERSED_Z
                    positionCS.z = min(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #else
                    positionCS.z = max(positionCS.z, UNITY_NEAR_CLIP_VALUE);
                #endif

                output.positionCS = positionCS;
                return output;
            }

            half4 ShadowFragment(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        // -------------------------------------------------------------------
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }

            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma vertex   DepthVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings DepthVertex(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(BendObjectPosition(input.positionOS));
                return output;
            }

            half4 DepthFragment(Varyings input) : SV_Target
            {
                return 0;
            }
            ENDHLSL
        }

        // -------------------------------------------------------------------
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }

            ZWrite On

            HLSLPROGRAM
            #pragma vertex   DepthNormalsVertex
            #pragma fragment DepthNormalsFragment
            #pragma multi_compile_instancing

            struct Attributes
            {
                float3 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS   : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings DepthNormalsVertex(Attributes input)
            {
                Varyings output = (Varyings)0;

                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                output.positionCS = TransformObjectToHClip(BendObjectPosition(input.positionOS));
                output.normalWS   = TransformObjectToWorldNormal(input.normalOS);
                return output;
            }

            half4 DepthNormalsFragment(Varyings input) : SV_Target
            {
                return half4(normalize(input.normalWS), 0.0);
            }
            ENDHLSL
        }
    }

    FallBack "Universal Render Pipeline/Unlit"
}
