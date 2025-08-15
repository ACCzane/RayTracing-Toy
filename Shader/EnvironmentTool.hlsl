#ifndef RAY_INCLUDE
#define RAY_INCLUDE

struct Ray
{
    float3 origin;
    float3 dir;
};

struct RayTracingMaterial
{
    float4 diffuseColour;
    float4 emissionColour;
};

#endif

#ifndef SUN_PARAM
#define SUN_PARAM
// 环境光照参数
float3 _SkyColourHorizon;
float3 _SkyColourZenith;
float3 _GroundColour;
float3 _SunLightDirection;
float _SunIntensity;
float _Sunfocus;
#endif

float3 GetEnviromentLight(Ray ray)
{
    float skyGradientT = pow(smoothstep(0, 0.4, ray.dir.y), 0.35);
    float3 skyGradient = lerp(_SkyColourHorizon, _SkyColourZenith, skyGradientT);
    float sun = pow(max(0, dot(ray.dir, -_SunLightDirection)), _Sunfocus) * _SunIntensity;

    //Combine Ground, sky, and Sun
    float groundToSkyT = smoothstep(-0.01, 0, ray.dir.y);
    float sunMask = groundToSkyT >= 1;
    return lerp(_GroundColour, skyGradient, groundToSkyT) + sun * sunMask;
}

