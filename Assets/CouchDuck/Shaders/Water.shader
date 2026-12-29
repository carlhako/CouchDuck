// The lake. The surface is flat, the waves are only in how it reflects the sky. Close by you look into it and see the ground,
// further away it is a mirror. The colours of the sky are numbers here, so another time of day only needs other numbers.
Shader "CouchDuck/Water"
{
    Properties
    {
        [MainColor] _BaseColor("The water itself", Color) = (0.13, 0.27, 0.28, 1)
        _Horizon("Sky at the horizon", Color) = (0.62, 0.8, 0.9, 1)
        _Zenith("Sky above", Color) = (0.27, 0.38, 0.56, 1)
        _FarShore("Land across the lake", Color) = (0.15, 0.22, 0.13, 1)
        _FarShoreHigh("How high that is, with the trees", Range(0, 0.2)) = 0.09
        _Murk("How murky it is", Range(0, 2)) = 0.4
        _Waves("How rough it is", Range(0, 3)) = 1
        _Lap("How far it goes up and down at the beach, in metres", Range(0, 0.018)) = 0.014
    }

    SubShader
    {
        // Before everything else you can see through. Smoke is always above it.
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Transparent" "Queue" = "Transparent-100" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One OneMinusSrcAlpha
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma vertex Place
            #pragma fragment Paint
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _Horizon;
                half4 _Zenith;
                half4 _FarShore;
                half _FarShoreHigh;
                half _Murk;
                half _Waves;
                half _Lap;
            CBUFFER_END

            // Set by Ripples.cs: x, z, seconds old, strength. Both numbers are in there too.
            #define RINGS 16
            #define RING_SECONDS 4.0
            float4 _Ripples[RINGS];

            struct Corner
            {
                float4 position : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Spot
            {
                float4 position : SV_POSITION;
                float3 world : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // The stereo lines draw it for both eyes at once. Without them one eye sees nothing.
            Spot Place(Corner corner)
            {
                Spot spot;
                UNITY_SETUP_INSTANCE_ID(corner);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(spot);
                spot.world = TransformObjectToWorld(corner.position.xyz);
                // Only close to the couch, where you can see the edge crawl up the beach.
                float near = 1 - smoothstep(10, 25, length(spot.world.xz));
                spot.world.y += _Lap * near * sin(_Time.y * 0.9 + spot.world.x * 0.35 + sin(_Time.y * 0.37));
                spot.position = TransformWorldToHClip(spot.world);
                return spot;
            }

            float Random(float2 cell)
            {
                float3 mixed = frac(cell.xyx * 0.1031);
                mixed += dot(mixed, mixed.yzx + 33.33);
                return frac((mixed.x + mixed.y) * mixed.z);
            }

            // Smooth hills between random heights. Only how steep they are, which way.
            float2 Slope(float2 at)
            {
                float2 cell = floor(at), f = frac(at);
                float2 u = f * f * f * (f * (f * 6 - 15) + 10), du = 30 * f * f * (f * (f - 2) + 1);
                float a = Random(cell), b = Random(cell + float2(1, 0)), c = Random(cell + float2(0, 1)), d = Random(cell + float2(1, 1));
                return du * (float2(b - a, c - a) + (a - b - c + d) * u.yx);
            }

            float Hill(float2 at)
            {
                float2 cell = floor(at), u = smoothstep(0, 1, frac(at));
                return lerp(lerp(Random(cell), Random(cell + float2(1, 0)), u.x), lerp(Random(cell + float2(0, 1)), Random(cell + float2(1, 1)), u.x), u.y);
            }

            // Waves smaller than a pixel would sparkle, so they go before they get that small. `kept` is how much is left of them.
            float2 Wave(float2 at, float pixel, float perMetre, float2 wind, float steep, inout float kept)
            {
                float share = saturate(1.6 - 2.5 * pixel * perMetre);
                kept += share * steep;
                return share > 0 ? Slope(at * perMetre + wind * _Time.y) * steep * share : 0;
            }

            half3 Sky(half high)
            {
                half3 sky = lerp(_Horizon.rgb, _Zenith.rgb, pow(saturate(high), 0.6));
                return lerp(_FarShore.rgb, sky, smoothstep(_FarShoreHigh * 0.5, _FarShoreHigh * 1.5, high));
            }

            half4 Paint(Spot spot) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(spot);
                float2 at = spot.world.xz;
                float pixel = max(length(ddx(at)), length(ddy(at)));

                float kept = 0;
                float2 slope = Wave(at, pixel, 0.31, float2(0.16, 0.09), 0.022, kept);
                slope += Wave(at.yx, pixel, 0.83, float2(-0.21, 0.3), 0.022, kept);
                slope += Wave(at, pixel, 2.1, float2(0.5, -0.36), 0.02, kept);
                slope += Wave(at.yx, pixel, 5.3, float2(0.7, 0.9), 0.014, kept);
                float lost = 1 - kept / 0.078;
                slope *= _Waves;

                float foam = 0;
                for (int i = 0; i < RINGS; i++)
                {
                    float4 ring = _Ripples[i];
                    if (ring.w <= 0) continue;
                    float2 way = at - ring.xy;
                    float far = length(way);
                    float fade = 1 - ring.z / RING_SECONDS;
                    float along = (far - 0.2 - 1.1 * ring.z) / (0.3 + 0.12 * ring.z);
                    slope += way / max(far, 0.01) * cos(along * 4.5) * exp(-along * along) * fade * fade * ring.w * 0.28;
                    // White where it fell in, for a moment.
                    float white = saturate(1.3 - far / (ring.w * (0.45 + 0.5 * ring.z))) * saturate(1 - ring.z / 1.6);
                    foam = max(foam, white);
                }

                half3 normal = normalize(half3(-slope.x, 1, -slope.y));
                half3 view = normalize(GetWorldSpaceViewDir(spot.world));
                half facing = saturate(dot(normal, view));
                half mirror = 0.02 + 0.98 * pow(1 - facing, 5);
                half3 bounced = reflect(-view, normal);
                // The waves that are too small to draw still turn some of the mirror up to the sky.
                // And close by none of it shows the land, or a steep ring gets a black edge.
                half3 sky = Sky(max(abs(bounced.y), view.y * 0.5) + 0.1 * _Waves * lost);

                Light sun = GetMainLight();
                half3 light = sun.color * saturate(sun.direction.y) * 0.7 + SampleSH(half3(0, 1, 0)) * 0.6;
                half solid = 1 - exp(-_Murk / max(view.y, 0.05));
                sky += sun.color * pow(saturate(dot(bounced, sun.direction)), 350) * 4;

                half4 colour = half4(lerp(_BaseColor.rgb * light * solid, sky, mirror), lerp(solid, 1, mirror));
                foam = smoothstep(0.3, 0.6, foam * (0.7 * Hill(at * 7) + 0.7 * Hill(at.yx * 17)));
                return lerp(colour, half4(light * 0.9, 1), foam * 0.75);
            }
            ENDHLSL
        }
    }
}
