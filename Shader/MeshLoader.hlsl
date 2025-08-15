#ifndef MESH_LOARDER
#define MESH_LOARDER
struct Triangle
{
    float3 posA;
    float3 posB;
    float3 posC;
    float3 normalA;
    float3 normalB;
    float3 normalC;
};

struct MeshInfo
{
    uint firstTriangleIndex;
    uint numTriangles;
    float3 boundsMin;
    float3 boundsMax;
    RayTracingMaterial material;
};

StructuredBuffer<Triangle> Triangles;
StructuredBuffer<MeshInfo> AllMeshInfo;
int NumMeshes;

#endif