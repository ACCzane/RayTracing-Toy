using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class MathClass
{
    #region MathTools

    // 角度转弧度的常量
    public static float Deg2Rad = Mathf.PI / 180f;
    // 计算正切值的方法
    public static float Tan(float angleRad)
    {
        return Mathf.Tan(angleRad);
    }

    #endregion
}
