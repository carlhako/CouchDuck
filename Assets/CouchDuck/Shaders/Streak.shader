// The glowing streak of a bullet, on a line that always faces you: white hot in the middle, the colour of the line around it, soft at the edges.
Shader "CouchDuck/Streak"
{
    Properties
    {
        _Core("How wide the white middle is", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            // Not added to what is behind it, because on a bright sky you would hardly see that.
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Core;
            CBUFFER_END

            struct Corner
            {
                float4 position : POSITION;
                // Along the line and across it.
                float2 uv : TEXCOORD0;
                half4 colour : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                half4 colour : COLOR;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // The stereo lines draw it for both eyes at once. Without them one eye sees nothing.
            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                spot.position = TransformObjectToHClip(corner.position.xyz);
                spot.uv = corner.uv;
                spot.colour = corner.colour;
                return spot;
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                half middle = 1 - abs(spot.uv.y * 2 - 1);
                half white = smoothstep(1 - _Core, 1, middle);
                // Fades towards the barrel, but slowly: from behind the gun the first few metres are nearly all you see of a long one.
                half tail = pow(saturate(spot.uv.x), 0.35);
                half edge = smoothstep(0, 0.5, middle) * tail;
                return half4(lerp(spot.colour.rgb, 1, white), spot.colour.a * edge);
            }
            ENDHLSL
        }
    }
}
