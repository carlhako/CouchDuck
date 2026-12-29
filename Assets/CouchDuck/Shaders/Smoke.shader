// A puff of smoke: a ball you can see through, thick in the middle and gone at the edge. Real balls and not flat pictures,
// because in a headset you see that a picture is flat.
Shader "CouchDuck/Smoke"
{
    Properties
    {
        [MainColor] _BaseColor("Colour", Color) = (1, 1, 1, 1)
        _Softness("How far the edge fades inwards", Range(0.5, 4)) = 1.6
        _Shade("How dark the side away from the sun is", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half _Softness;
                half _Shade;
            CBUFFER_END

            struct Corner
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                half4 colour : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
                half4 colour : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // The stereo lines draw it for both eyes at once. Without them one eye sees nothing.
            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                spot.world = TransformObjectToWorld(corner.position.xyz);
                spot.position = TransformWorldToHClip(spot.world);
                spot.normal = TransformObjectToWorldNormal(corner.normal);
                spot.colour = corner.colour;
                return spot;
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                half3 normal = normalize(spot.normal);
                half thick = saturate(dot(normal, normalize(GetWorldSpaceViewDir(spot.world))));

                // By the light there is, so it is not bright at night.
                Light sun = GetMainLight();
                half lit = lerp(1 - _Shade, 1, 0.5 + 0.5 * dot(normal, sun.direction));
                half3 light = sun.color * lit * 0.6 + SampleSH(half3(0, 1, 0)) * 0.6;

                half4 colour = _BaseColor * spot.colour;
                return half4(colour.rgb * light, colour.a * pow(thick, _Softness));
            }
            ENDHLSL
        }
    }
}
