Shader "Custom/RayTracingTest"
{
    Properties
    {
        _SkyColourHorizon ("SkyColourHorizon", Color) = (0.3,1,1,1)
        _SkyColourZenith ("SkyColourZenith", Color) = (1,0.3,0.1,1)
        _GroundColour ("GroundColour", Color) = (0,0,0,1)
        _SunLightDirection ("SunLightDirection", Vector) = (1,1,1)
        _SunIntensity ("SunIntensity", Float) = 1.0
        _Sunfocus ("Sunfocus", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            HLSLPROGRAM    
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Assets/Shader/RayTracingTool.hlsl"        //包含了#include "Assets/Shader/RandomizeTool.hlsl"

            #pragma vertex vert
            #pragma fragment frag
            
            float3 ViewParams;
            float4x4 CamLocalToWorldMatrix;

            //环境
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
            
            //帧累加
            Texture2D _MainTexOld;
            SamplerState sampler_MainTexOld;
            int NumRenderedFrames;
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };
            
            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = TransformObjectToHClip(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            float4 frag (v2f i) : SV_Target
            {
                uint2 numPixels = _ScreenParams.xy;
                uint2 pixelCoord = i.uv * numPixels;
                uint pixelIndex = pixelCoord.y * numPixels.x + pixelCoord.x;
                uint rngState = pixelIndex + NumRenderedFrames * 7190;

                //Create ray
                float3 viewPointLocal = float3(i.uv - 0.5, 1) * ViewParams;
                float3 viewPoint = mul(CamLocalToWorldMatrix, float4(viewPointLocal, 1));

                Ray ray;
                ray.origin = _WorldSpaceCameraPos;
                ray.dir = normalize(viewPoint - ray.origin);

                //calculate pixel colour
                float3 totalIncomingLight = 0;

                for (int rayIndex = 0; rayIndex < NumRaysPerPixel; rayIndex++)
                {
                    totalIncomingLight += Trace(ray, rngState);
                }

                float3 pixelCol = totalIncomingLight / NumRaysPerPixel;
                float4 newRender = float4(pixelCol, 1);
                
                // 帧混合逻辑
                float4 oldRender = _MainTexOld.Sample(sampler_MainTexOld, i.uv);
                float weight = 1.0 / (NumRenderedFrames + 1);
                float4 accumulatedAverage = oldRender * (1 - weight) + newRender * weight;

                return accumulatedAverage;
            }

            ENDHLSL
        }
    }
    FallBack "Diffuse"
}