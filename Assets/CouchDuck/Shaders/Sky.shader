// The sky: from the horizon up, the sun or the moon, clouds that drift, and lightning. The numbers come from looks.json, see Weather.hlsl.
Shader "CouchDuck/Sky"
{
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Background" "Queue" = "Background" "PreviewType" = "Skybox" }

        Pass
        {
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Weather.hlsl"

            struct Corner
            {
                float4 position : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                float3 way : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                spot.position = TransformObjectToHClip(corner.position.xyz);
                spot.way = corner.position.xyz;
                return spot;
            }

            float Hill(float2 at)
            {
                float2 cell = floor(at), u = smoothstep(0, 1, frac(at));
                return lerp(lerp(WeatherRandom(cell), WeatherRandom(cell + float2(1, 0)), u.x),
                    lerp(WeatherRandom(cell + float2(0, 1)), WeatherRandom(cell + float2(1, 1)), u.x), u.y);
            }

            // Jagged, from the clouds down to behind the hills.
            half Bolt(float3 way)
            {
                float2 to = float2(sin(_Bolt.x), cos(_Bolt.x));
                float ahead = dot(way.xz, to);
                if (ahead <= 0.1 || way.y > 0.42) return 0;
                float across = dot(way.xz, float2(to.y, -to.x)) / ahead, high = way.y / ahead;
                float bend = (Hill(float2(high * 14, _Bolt.y)) - 0.5) * 0.11 + (Hill(float2(high * 47, _Bolt.y + 7)) - 0.5) * 0.035;
                float off = abs(across - bend);
                return (smoothstep(0.0045, 0.001, off) + 0.15 * smoothstep(0.05, 0, off)) * smoothstep(0.42, 0.3, way.y);
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                float3 way = normalize(spot.way);
                half3 sky = ClearSky(way);
                half near = saturate(dot(way, _SunWay));
                half disc = smoothstep(0.99955, 0.9997, near);

                half cover = 0;
                if (way.y > 0.01)
                {
                    // On a flat ceiling, so they get smaller towards the horizon.
                    float2 at = way.xz / (way.y + 0.12) * 1.5 + float2(0.83, 0.56) * _Time.y * 0.006 * (0.5 + _WindNow);
                    float thick = 0.55 * Hill(at) + 0.28 * Hill(at * 2.1 + 5.2) + 0.17 * Hill(at * 4.7 + 1.7);
                    half enough = lerp(0.82, 0.12, _Clouds);
                    cover = smoothstep(enough, enough + 0.3, thick) * smoothstep(0.02, 0.22, way.y) * 0.85;
                    // The thick parts are darker, and near the sun the edges light up.
                    half3 cloud = _CloudColour * lerp(1.12, 0.72, smoothstep(enough + 0.1, enough + 0.5, thick));
                    cloud += _SkyGlow * pow(near, 6) * 0.35 * (1 - cover * 0.5);
                    cloud += FLASH * _FlashNow * (0.08 + 0.3 * thick);
                    sky = lerp(sky, cloud, cover);
                }

                sky += _SkyGlow * disc * (1 - cover);
                if (_FlashNow > 0.01) sky += half3(0.85, 0.9, 1) * Bolt(way) * _FlashNow * _Bolt.z;
                return half4(sky, 1);
            }
            ENDHLSL
        }
    }
}
