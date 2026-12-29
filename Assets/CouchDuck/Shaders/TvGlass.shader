// The picture of the TV, as an old tube shows it: scanlines, a soft glow around bright things, and darker edges.
// The picture is not bent, so a button is exactly where you point.
Shader "CouchDuck/TV glass"
{
    Properties
    {
        [MainTexture] _BaseMap("Picture", 2D) = "black" {}
        [MainColor] _BaseColor("Colour", Color) = (1, 1, 1, 1)
        _Lines("How many scanlines", Float) = 80
        _LineDepth("How dark they are", Range(0, 1)) = 0.55
        _Glow("Glow", Range(0, 1)) = 0.3
        _Edge("How dark the edges are", Range(0, 1)) = 0.45
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            float _Lines;
            half _LineDepth;
            half _Glow;
            half _Edge;
        CBUFFER_END

        struct Corner
        {
            float4 position : POSITION;
            float2 uv : TEXCOORD0;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        struct Spot
        {
            float4 position : SV_POSITION;
            float2 uv : TEXCOORD0;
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
            return spot;
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                half3 picture = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, spot.uv).rgb;

                // The small versions of the picture are blurry, and that is the glow.
                half3 blur = SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, spot.uv, 3).rgb + SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, spot.uv, 4.5).rgb;
                picture += blur * _Glow * 0.5;

                // Lines thinner than a few pixels shimmer in a headset, so they fade away before they get there.
                float along = spot.uv.y * _Lines;
                half sharp = 1 - smoothstep(0.2, 0.45, fwidth(along));
                half dark = 0.5 + 0.5 * cos(along * TWO_PI);
                // Around a half on average, so the screen is as bright with lines as without.
                picture *= 1 + _LineDepth * (0.5 - dark) * sharp;

                float2 off = spot.uv * 2 - 1;
                off *= off;
                half edge = saturate((1 - off.x * off.x) * (1 - off.y * off.y));
                picture *= lerp(1 - _Edge, 1, sqrt(edge));
                return half4(picture * _BaseColor.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Depth
            #pragma multi_compile_instancing

            half Depth(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                return spot.position.z;
            }
            ENDHLSL
        }
    }
}
