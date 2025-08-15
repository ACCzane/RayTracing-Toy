using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct MeshInfo
{
    uint firstTriangleIndex;
    uint numTriangles;
    Vector3 boundsMin;
    Vector3 boundsMax;
    //RayTracingMaterial
    Vector4 diffuseColour;
    Vector4 emissionColour;
}

public class RayTracedMesh : MonoBehaviour
{
    // [SerializeField] private MeshFilter meshFilter;
    private MeshRenderer _meshRenderer;
    private MeshFilter _meshFilter;

    private Mesh _mesh;

    [SerializeField] private Material material;
    
    private int _meshCount;
    
    private void Start()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _meshFilter = GetComponent<MeshFilter>();
        
        _mesh = _meshFilter.mesh;
        
        InitParam();
    }

    private void InitParam()
    {
        _meshCount = _mesh.triangles.Length;
        // _mesh.ver
    }
}
