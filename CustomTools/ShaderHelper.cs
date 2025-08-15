
using UnityEngine;

// Shader工具类
public static class ShaderHelper
{
    public static void InitMaterial(Shader shader, ref Material material)
    {
        if (material == null && shader != null)
        {
            material = new Material(shader);
        }
        else if (material != null && shader != null && material.shader != shader)
        {
            material.shader = shader;
        }
    }
}
