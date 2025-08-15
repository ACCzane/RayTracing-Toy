using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct SphereData
{
    public Vector3 position;
    public float radius;
    public Color diffuseColour;
    public Color emittedColour;          //alpha值控制强度
};

public class SphereBufferController : MonoBehaviour
{
    //GameObject数据
    [SerializeField] private TestSphere.Sphere[] spheres;
    //ComputeBuffer所需的数据
    private SphereData[] sphereData;
    //光追材质
    [SerializeField] private Material rayTracingMaterial;
    ComputeBuffer sphereBuffer;

    private void Start()
    {
        SetBuffer();
        
        rayTracingMaterial.SetBuffer("SpheresBuffer", sphereBuffer);
        rayTracingMaterial.SetInt("NumSpheres", spheres.Length);
    }

    private void Update()
    {
        SetBuffer();
        
        rayTracingMaterial.SetBuffer("SpheresBuffer", sphereBuffer);
        rayTracingMaterial.SetInt("NumSpheres", spheres.Length);
    }

    private void OnDestroy()
    {
        if (sphereBuffer != null)
        {
            sphereBuffer.Release();
        }
    }

    void SetBuffer()
    {
        //准备要传输到Buffer的数据
        sphereData = new SphereData[spheres.Length];
        for (int i = 0; i < spheres.Length; i++)
        {
            sphereData[i].position = spheres[i].position;
            sphereData[i].radius = spheres[i].radius;
            sphereData[i].emittedColour = spheres[i].emittedColor;
            sphereData[i].diffuseColour = spheres[i].diffuseColor;
        }
        
        //链接Material的Buffer
        sphereBuffer = new ComputeBuffer(spheres.Length, sizeof(float) * 12);
        sphereBuffer.SetData(sphereData);
    }
}
