using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayTracingController : MonoBehaviour
{
    [SerializeField] private int maxBounceCount;
    [SerializeField] private int numRaysPerPixel;
    [SerializeField] private Material rayTracingMat;
    
    private void Update()
    {
        rayTracingMat.SetInt("MaxBounceCount", maxBounceCount);
        rayTracingMat.SetInt("NumRaysPerPixel", numRaysPerPixel);
    }
}
