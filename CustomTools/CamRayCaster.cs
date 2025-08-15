using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct DebugPointCount
{
    public int x;
    public int y;
}

public class CamRayCaster : MonoBehaviour
{

    [SerializeField] private DebugPointCount debugPointCount;
    //获取主相机
    [SerializeField] private Camera cam;
    [SerializeField] private Transform camT;

    private void Start()
    {
        //硬编码DebugPointCount
        debugPointCount.x = 19;
        debugPointCount.y = 10;
    }

    void CameraRayTest()
    {
        float planeHeight = cam.nearClipPlane * MathClass.Tan(cam.fieldOfView * 0.5f * MathClass.Deg2Rad) * 2;
        float planeWidth = planeHeight * cam.aspect;
        Vector3 bottomLeftLocal = new Vector3(-planeWidth / 2, -planeHeight / 2, cam.nearClipPlane);

        for (int x = 0; x < debugPointCount.x; x++)
        {
            for (int y = 0; y < debugPointCount.y; y++)
            {
                float tx = x / (debugPointCount.x - 1f);            //0:leftEdge, 1:rightEdge
                float ty = y / (debugPointCount.y - 1f);
                
                Vector3 pointLocal = bottomLeftLocal + new Vector3(planeWidth * tx, planeHeight * ty, 0);
                Vector3 point = camT.position + camT.right * pointLocal.x + camT.up * pointLocal.y + camT.forward * pointLocal.z;
                Vector3 dir = (point - camT.position).normalized;

                DrawPoint(point, 0.01f);
                DrawArrow(camT.position, point);
            }
        }
    }

    private void Update()
    {
        // CameraRayTest();
    }

    void DrawPoint(Vector3 position, float size = 0.05f, Color? color = null)
    {
        Color prevColor = Gizmos.color;
        Gizmos.color = color ?? Color.white;
        Gizmos.DrawSphere(position, size);
        Gizmos.color = prevColor;
    }

    void DrawArrow(Vector3 start, Vector3 end)
    {
        Gizmos.DrawLine(start, end);
    }

    private void OnDrawGizmos()
    {
        CameraRayTest();
    }

    
}
