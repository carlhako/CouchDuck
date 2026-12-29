// What all our shaders know about the time of day and the weather. LookPaint.cs sets every number in here, from looks.json.
#ifndef COUCHDUCK_WEATHER
#define COUCHDUCK_WEATHER

float3 _SunWay;
half3 _SkyHigh, _SkyLow, _SkyGlow, _CloudColour, _WaterColour, _FarShore;
half _Clouds, _WindNow, _RainNow;
// Lightning: how bright it is right now, from 0 to 1. Then where: which way it is from the couch, and what it looks like.
half _FlashNow;
float4 _Bolt;

static const half3 FLASH = half3(0.55, 0.62, 0.8);

float WeatherRandom(float2 cell)
{
    float3 mixed = frac(cell.xyx * 0.1031);
    mixed += dot(mixed, mixed.yzx + 33.33);
    return frac((mixed.x + mixed.y) * mixed.z);
}

// The sky without clouds. The water mirrors this one.
half3 ClearSky(float3 way)
{
    half high = saturate(way.y);
    half3 sky = lerp(_SkyLow, _SkyHigh, pow(high, 0.55));
    half near = saturate(dot(way, _SunWay));
    sky += _SkyGlow * (0.28 * pow(near, 5) * (1 - high) + 0.3 * pow(near, 40));
    // Clouds take the colour out of it.
    sky = lerp(sky, _CloudColour, _Clouds * _Clouds * 0.6 * smoothstep(0, 0.5, high));
    return sky + FLASH * _FlashNow * (0.08 + 0.12 * _Clouds);
}
#endif
