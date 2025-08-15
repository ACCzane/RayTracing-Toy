using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class RayTracingRenderFeature : ScriptableRendererFeature
{
    [System.Serializable]
    public class RayTracingSettings
    {
        public Shader rayTracingShader;
        public Material rayTracingMaterial;
    }

    public RayTracingSettings settings = new RayTracingSettings();
    RayTracingRenderPass pass;

    public override void Create()
    {
        pass = new RayTracingRenderPass(settings);
        pass.renderPassEvent = RenderPassEvent.AfterRendering;
    }

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        renderer.EnqueuePass(pass);
    }
}

public class RayTracingRenderPass : ScriptableRenderPass
{
    RayTracingRenderFeature.RayTracingSettings settings;
    RenderTargetIdentifier currentTarget;

    // 帧累积相关
    RenderTexture accumulationRT;
    RenderTexture currentFrameRT;
    int frameCount = 0;
    int lastWidth = 0, lastHeight = 0;

    public RayTracingRenderPass(RayTracingRenderFeature.RayTracingSettings settings)
    {
        this.settings = settings;
    }

    public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
    {
        currentTarget = renderingData.cameraData.renderer.cameraColorTargetHandle;
    }

    void EnsureRTs(int width, int height)
    {
        if (accumulationRT == null || currentFrameRT == null || lastWidth != width || lastHeight != height)
        {
            if (accumulationRT != null) accumulationRT.Release();
            if (currentFrameRT != null) currentFrameRT.Release();

            accumulationRT = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat);
            accumulationRT.Create();
            currentFrameRT = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBFloat);
            currentFrameRT.Create();

            lastWidth = width;
            lastHeight = height;
            frameCount = 0; // 分辨率变化时重置累积
        }
    }

    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        if (settings.rayTracingMaterial == null)
            return;

        Camera cam = renderingData.cameraData.camera;
        int width = renderingData.cameraData.cameraTargetDescriptor.width;
        int height = renderingData.cameraData.cameraTargetDescriptor.height;
        EnsureRTs(width, height);

        float planeHeight = cam.nearClipPlane * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2;
        float planeWidth = cam.aspect * planeHeight;
        settings.rayTracingMaterial.SetVector("ViewParams", new Vector3(planeWidth, planeHeight, cam.nearClipPlane));
        settings.rayTracingMaterial.SetMatrix("CamLocalToWorldMatrix", cam.transform.localToWorldMatrix);

        // 传递上一帧纹理和帧数
        settings.rayTracingMaterial.SetTexture("_MainTexOld", accumulationRT);
        settings.rayTracingMaterial.SetInt("NumRenderedFrames", frameCount);

        // 传递环境光照参数（实时更新）
        settings.rayTracingMaterial.SetVector("SkyColourHorizon", new Vector3(1f, 0.5f, 0.3f)); // 地平线颜色（橙色）
        settings.rayTracingMaterial.SetVector("SkyColourZenith", new Vector3(0.2f, 0.4f, 1f));  // 天顶颜色（蓝色）
        settings.rayTracingMaterial.SetVector("GroundColour", new Vector3(0.2f, 0.3f, 0.1f));   // 地面颜色（绿色）
        settings.rayTracingMaterial.SetVector("SunLightDirection", new Vector3(0.3f, 0.7f, 0.2f).normalized); // 太阳方向
        settings.rayTracingMaterial.SetFloat("SunIntensity", 2f);     // 太阳强度
        settings.rayTracingMaterial.SetFloat("Sunfocus", 500f);       // 太阳聚焦度

        CommandBuffer cmd = CommandBufferPool.Get("RayTracingPass");

        // 渲染到当前帧RT
        cmd.Blit(null, currentFrameRT, settings.rayTracingMaterial);

        // 拷贝当前帧到累积RT，为下一帧做准备
        cmd.Blit(currentFrameRT, accumulationRT);

        // 输出到屏幕
        cmd.Blit(currentFrameRT, currentTarget);

        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);

        frameCount++;
    }

    public override void OnCameraCleanup(CommandBuffer cmd)
    {
        
    }
}
