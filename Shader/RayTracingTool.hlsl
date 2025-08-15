#include "Assets/Shader/RandomizeTool.hlsl"
#include "Assets/Shader/EnvironmentTool.hlsl"
#include "Assets/Shader/MeshLoader.hlsl"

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

struct HitInfo
{
    bool didHit;
    float dst;
    float3 hitPoint;
    float3 normal;
    RayTracingMaterial material;
};

struct Sphere
{
    float3 position;
    float radius;
    RayTracingMaterial material;
};

StructuredBuffer<Sphere> SpheresBuffer;
StructuredBuffer<Triangle> TrianglesBuffer;

int NumSpheres;

int MaxBounceCount;

int NumRaysPerPixel;

// 检测射线与球体的相交
HitInfo RaySphere(Ray ray, float3 sphereCentre, float sphereRadius)
{
    HitInfo hitInfo = (HitInfo)0;
    float3 offsetRayOrigin = ray.origin - sphereCentre;
    // From the equation: sqrlength(rayOrigin + rayDir * dst) = radius^2
    // Solving for dst results in a quadratic equation with coefficients:
    float a = dot(ray.dir, ray.dir); // a = 1 (assuming unit vector)
    float b = 2 * dot(offsetRayOrigin, ray.dir);
    float c = dot(offsetRayOrigin, offsetRayOrigin) - sphereRadius * sphereRadius;
    // Quadratic discriminant
    float discriminant = b * b - 4 * a * c;

    // No solution when d < 0 (ray misses sphere)
    if (discriminant >= 0) {
        // Distance to nearest intersection point (from quadratic formula)
        float dst = (-b - sqrt(discriminant)) / (2 * a);

        // Ignore intersections that occur behind the ray
        if (dst >= 0) {
            hitInfo.didHit = true;
            hitInfo.dst = dst;
            hitInfo.hitPoint = ray.origin + ray.dir * dst;
            hitInfo.normal = normalize(hitInfo.hitPoint - sphereCentre);
        }
    }
    return hitInfo;
}

// 检测射线碰撞
HitInfo CalculateRayCollision_Sphere(Ray ray)
{
    HitInfo closestHit = (HitInfo)0;
    closestHit.dst = 1.#INF;

    for (int i = 0; i < NumSpheres; i++)
    {
        Sphere sphere = SpheresBuffer[i];
        HitInfo hit_info = RaySphere(ray, sphere.position, sphere.radius);

        if (hit_info.didHit && hit_info.dst < closestHit.dst)
        {
            closestHit = hit_info;
            closestHit.material = sphere.material;
        }
    }
    
    return closestHit;
}

HitInfo RayTriangle(Ray ray, Triangle tri)
{
    float3 edgeAB = tri.posB - tri.posA;
    float3 edgeAC = tri.posC - tri.posA;
    float3 normalVector = cross(edgeAB, edgeAC);
    float3 ao = ray.origin - tri.posA;
    float3 dao = cross(ao, ray.dir);

    float determinant = -dot(ray.dir, normalVector);
    float invDet = 1 / determinant;

    float dst = dot(ao, normalVector) * invDet;
    float u = dot(edgeAC, dao) * invDet;
    float v = -dot(edgeAB, dao) * invDet;
    float w = 1 - u - v;

    HitInfo hitInfo;
    hitInfo.didHit = determinant >= 1E-6 && dst >= 0 && u >= 0 && v >= 0 && w >= 0;
    hitInfo.hitPoint = ray.origin + ray.dir * dst;
    hitInfo.normal = normalize(tri.normalA * w * tri.normalB * u + tri.normalC * v);
    hitInfo.dst = dst;
    return hitInfo;
}

HitInfo CalculateRayCollision_Triangle(Ray ray)
{
    HitInfo closestHit = (HitInfo)0;
    closestHit.dst = 1.#INF;

    for (int meshIndex = 0; meshIndex < NumMeshes; meshIndex++)
    {
        MeshInfo meshInfo = AllMeshInfo[meshIndex];
        //包围盒检测
        // if (!RayBoundingBox(ray, meshInfo.boundsMin, meshInfo.boundsMax))
        // {
        //     continue;
        // }

        for (int i = 0; i < meshInfo.numTriangles; i++)
        {
            int triIndex = meshInfo.firstTriangleIndex + i;
            Triangle tri = Triangles[triIndex];
            HitInfo hitInfo = RayTriangle(ray, tri);

            if (hitInfo.didHit && hitInfo.dst < closestHit.dst)
            {
                closestHit = hitInfo;
                closestHit.material = meshInfo.material;
            }
        }
    }
}

float3 Trace(Ray ray, inout uint rngState)
{
    float3 incomingLight = 0;
    float3 rayColour = 1;

    for (int i = 0; i <= MaxBounceCount; i++)
    {
        HitInfo hitInfo = CalculateRayCollision_Sphere(ray);
        if (hitInfo.didHit)
        {
            ray.origin = hitInfo.hitPoint;
            ray.dir = RandomHemisphereDirection(hitInfo.normal, rngState);

            RayTracingMaterial material = hitInfo.material;
            float3 emittedLight = material.emissionColour.xyz * (material.emissionColour.w * 10);
            float lightStrenth = dot(hitInfo.normal, ray.dir);
            incomingLight += emittedLight * rayColour * 10;
            rayColour *= material.diffuseColour * lightStrenth * 2;
        }else
        {
            // incomingLight += GetEnviromentLight(ray) * rayColour;
            break;
        }
    }

    return incomingLight;
}
