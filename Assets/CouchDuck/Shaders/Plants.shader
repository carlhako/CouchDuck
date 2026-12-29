// Everything that grows. Looks like the other models, but bends in the wind. How far each corner may move is in the model itself:
// PlantSway.cs (Editor) puts it there when Unity reads the model. Gusts run over the land as long waves, so you see them coming over the grass.
Shader "CouchDuck/Plants"
{
    Properties
    {
        [MainTexture] _BaseMap("Palette", 2D) = "white" {}
        _Smoothness("Smoothness", Range(0, 1)) = 0.1
        _Wind("How hard it blows", Range(0, 3)) = 1
        _WindWay("Which way: x and z", Vector) = (0.83, 0, 0.56, 0)
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half _Smoothness;
            half _Wind;
            float4 _WindWay;
        CBUFFER_END

        // Where a corner is now. It depends only on where it was, so corners in the same spot stay together and nothing tears.
        // `sway` is in metres: x for the whole plant, y for its leaves.
        float3 Blown(float3 world, float2 sway)
        {
            float2 way = _WindWay.xz, across = float2(-way.y, way.x);
            float along = dot(world.xz, way), beside = dot(world.xz, across);
            // From 0 to 1. Twenty-five metres from one gust to the next.
            float gust = 0.5 + 0.5 * sin(along * 0.25 - _Time.y * 1.1 + 0.9 * sin(beside * 0.13 + _Time.y * 0.23));
            float rock = 0.22 * sin(_Time.y * 2.1 + along * 0.4 + beside * 0.3);
            float2 lean = way * (0.15 + 0.63 * gust + rock * (0.4 + 0.6 * gust));
            float2 flutter = float2(sin(_Time.y * 3.1 + world.x * 2.3 + world.y * 1.7), sin(_Time.y * 2.7 + world.z * 2.6 + world.y * 1.3));
            world.xz += (lean * sway.x + flutter * (0.35 + 0.65 * gust) * sway.y) * _Wind;
            return world;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            struct Corner
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 colour : TEXCOORD0;
                float2 sway : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                float2 colour : TEXCOORD0;
                float3 world : TEXCOORD1;
                half3 normal : TEXCOORD2;
                half fog : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                spot.world = Blown(TransformObjectToWorld(corner.position.xyz), corner.sway);
                spot.position = TransformWorldToHClip(spot.world);
                spot.normal = TransformObjectToWorldNormal(corner.normal);
                spot.colour = corner.colour;
                spot.fog = ComputeFogFactor(spot.position.z);
                return spot;
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                InputData place = (InputData)0;
                place.positionWS = spot.world;
                place.normalWS = normalize(spot.normal);
                place.viewDirectionWS = GetWorldSpaceNormalizeViewDir(spot.world);
                place.shadowCoord = TransformWorldToShadowCoord(spot.world);
                place.bakedGI = SampleSH(place.normalWS);
                place.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(spot.position);
                place.shadowMask = 1;

                SurfaceData surface = (SurfaceData)0;
                surface.albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, spot.colour).rgb;
                surface.smoothness = _Smoothness;
                surface.occlusion = 1;
                surface.alpha = 1;

                half4 colour = UniversalFragmentPBR(place, surface);
                colour.rgb = MixFog(colour.rgb, InitializeInputDataFog(float4(spot.world, 1), spot.fog));
                return half4(colour.rgb, 1);
            }
            ENDHLSL
        }

        // The shadow moves along.
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing

            float3 _LightDirection;

            struct Corner
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                float2 sway : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Place(Corner corner) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(corner);
                float3 world = Blown(TransformObjectToWorld(corner.position.xyz), corner.sway);
                float4 position = TransformWorldToHClip(ApplyShadowBias(world, TransformObjectToWorldNormal(corner.normal), _LightDirection));
                return ApplyShadowClamping(position);
            }

            half4 Paint() : SV_Target { return 0; }
            ENDHLSL
        }

        // For when Unity wants to know how far everything is before it draws.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing

            struct Corner
            {
                float4 position : POSITION;
                float2 sway : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                spot.position = TransformWorldToHClip(Blown(TransformObjectToWorld(corner.position.xyz), corner.sway));
                return spot;
            }

            half Paint(Spot spot) : SV_Target { return spot.position.z; }
            ENDHLSL
        }
    }
}
