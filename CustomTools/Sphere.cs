using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TestSphere
{
    public class Sphere : MonoBehaviour
    {
        public float radius;
        public Vector3 position;

        public Color diffuseColor;
        public Color emittedColor;


        [Header("Bounce Settings")]
        public float Height = 2f;      // 跳跃高度
        public float Duration = 4f;    // 单次跳跃时长（秒）

        private bool isBouncing = false;

        private void Start()
        {
            radius = transform.localScale.x / 2f;
            position = transform.position;;
        }

        private void Update()
        {
            Bounce();

            radius = transform.localScale.x / 2f;
            position = transform.position;;
        }

        public void Bounce()
        {
            if (!isBouncing)
                StartCoroutine(BounceCoroutine());
        }

        private IEnumerator BounceCoroutine()
        {
            isBouncing = true;
            Vector3 startPos = transform.position;
            float elapsed = 0f;

            while (elapsed < Duration)
            {
                float t = elapsed / Duration;
                // 使用抛物线插值（先上升后下降）
                float yOffset = 4 * Height * t * (1 - t);
                transform.position = new Vector3(startPos.x, startPos.y + yOffset, startPos.z);
                elapsed += Time.deltaTime;
                yield return null;
            }

            // 保证回到初始位置
            transform.position = startPos;
            isBouncing = false;
        }
    }
}

