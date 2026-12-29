// Something hollow you can see through, clear in the middle and bright at the edge: the shockwave of a special, and the ice around a frozen duck.
// From the inside you do not see it, so a wave that rolls over you never covers your view.
Shader "CouchDuck/Shell"
{
    Properties
    {
        [MainColor] _BaseColor("Colour", Color) = (1, 1, 1, 1)
        _Middle("How solid the middle is", Range(0, 1)) = 0
        _Edge("How thin the edge is", Range(0.5, 6)) = 3
        [Toggle] _Facets("Flat sides and sunlight, like ice", Float) = 0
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
                half _Middle;
                half _Edge;
                half _Facets;
            CBUFFER_END

            struct Corner
            {
                float4 position : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                half3 normal : TEXCOORD1;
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
                return spot;
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                half3 view = normalize(GetWorldSpaceViewDir(spot.world));
                // The real side of the triangle, always turned towards you.
                half3 side = normalize(cross(ddy(spot.world), ddx(spot.world)));
                side = dot(side, view) < 0 ? -side : side;
                half3 normal = _Facets > 0.5 ? side : normalize(spot.normal);

                half facing = saturate(dot(normal, view));
                half edge = pow(1 - facing, _Edge);
                half whole = 1;
                half3 colour = _BaseColor.rgb;
                if (_Facets > 0.5)
                {
                    Light sun = GetMainLight();
                    half shine = pow(saturate(dot(normal, normalize(sun.direction + view))), 24);
                    colour *= sun.color * (0.45 + 0.4 * saturate(dot(normal, sun.direction))) + SampleSH(normal) * 0.5;
                    colour += sun.color * shine;
                    edge = saturate(edge + shine);
                }
                else
                {
                    // Gone at the very edge, or you would see the corners of the ball.
                    whole = smoothstep(0, 0.3, facing);
                }

                return half4(colour, _BaseColor.a * lerp(_Middle, 1, edge) * whole);
            }
            ENDHLSL
        }
    }
}
