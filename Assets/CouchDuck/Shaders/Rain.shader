// Rain: thin streaks in a box around the couch. Rain.cs makes them once, and here they fall, so it costs next to nothing.
Shader "CouchDuck/Rain"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-50" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Weather.hlsl"

            // Metres, and metres per second.
            #define HIGH 12.0
            #define SPEED 10.0
            #define LONG 0.38

            struct Corner
            {
                // x and z are where it comes down, y is when, from 0 to 1.
                float4 position : POSITION;
                // Which side of the streak, which end, and its number from 0 to 1.
                float3 part : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                half2 part : TEXCOORD0;
                half seen : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                float3 falls = normalize(float3(0.83 * _WindNow * 0.8, -SPEED, 0.56 * _WindNow * 0.8));
                float high = HIGH * frac(corner.position.y - _Time.y * SPEED / HIGH);
                float3 world = float3(corner.position.x, high - 0.4, corner.position.z);
                // Where it was before it came down there.
                world.xz += falls.xz * high / falls.y;
                float3 view = world - GetCameraPositionWS();
                float far = length(view);
                // Always at least about a pixel wide, thinner ones would sparkle. Then they are fainter.
                float wide = max(0.0022, far * 0.0007);
                world += normalize(cross(falls, view)) * wide * corner.part.x + falls * LONG * (corner.part.y - 0.5);
                spot.position = TransformWorldToHClip(world);
                spot.part = corner.part.xy;
                // None right in front of your eyes, and fewer when it rains less.
                spot.seen = smoothstep(1.2, 2.5, far) * (1 - smoothstep(12, 17, far)) * step(corner.part.z, _RainNow) * saturate(0.0045 / wide);
                return spot;
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                half3 light = SampleSH(half3(0, 1, 0)) * 1.6 + GetMainLight().color * 0.5 + FLASH * _FlashNow * 0.5;
                half ends = spot.part.y * (1 - spot.part.y) * 4;
                return half4(light, 0.34 * ends * spot.seen);
            }
            ENDHLSL
        }
    }
}
