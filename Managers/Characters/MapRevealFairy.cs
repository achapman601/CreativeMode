using CreativeMode;
using eots.bepinex.mod.creative.Core;
using SSSGame.Network;
using SSSGame.UI;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public class MapRevealFairy : MonoBehaviour
    {
        public float radius;              // assigned at spawn
        public Vector3 origin;            // center point
        public float orbitTime = 60f;     // configurable: seconds per full orbit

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

            // Angular speed so orbit completes in orbitTime seconds
            float angleSpeed = 360f / orbitTime;

            currentAngle += angleSpeed * Time.deltaTime;
            if (currentAngle >= 360f)
            {
                Plugin.Log.LogInfo($"[MapRevealFairy] Completed circle at radius {radius}. Destroying fairy.");
                Destroy(gameObject);
                return;
            }

            // Compute new position along the circle
            float rad = currentAngle * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * radius;
            float z = Mathf.Sin(rad) * radius;

            transform.position = origin + new Vector3(x, 0f, z);
        }
    }
}