using CreativeMode;
using SSSGame.UI;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public class MapRevealFairy : MonoBehaviour
    {
        public float baseAngleSpeed = 180f * 1.5f;   // 50% faster
        public float angleDecayFactor = 0.0005f;     // how much speed decreases per unit radius
        public float radius;                         // assigned at spawn
        public Vector3 origin;                       // center point

        private float currentAngle = 0f;
        private bool registered = false;

        void Start()
        {
            Plugin.Log.LogInfo($"[MapRevealFairy] Starting circle at radius {radius} from {origin}...");
        }

        void Update()
        {
            if (!registered)
            {
                var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
                if (mapManager != null)
                {
                    mapManager.RegisterExplorer(transform);
                    registered = true;
                }
            }

            float angleSpeed = baseAngleSpeed * (1f - angleDecayFactor * radius);
            angleSpeed = Mathf.Max(30f, angleSpeed);

            currentAngle += angleSpeed * Time.deltaTime;
            if (currentAngle >= 360f)
            {
                Plugin.Log.LogInfo($"[MapRevealFairy] Completed circle at radius {radius}. Destroying fairy.");
                Destroy(gameObject);
                return;
            }

            float rad = currentAngle * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * radius;
            float z = Mathf.Sin(rad) * radius;

            transform.position = origin + new Vector3(x, 0f, z);
        }
    }
}