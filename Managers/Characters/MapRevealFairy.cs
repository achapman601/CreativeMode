using CreativeMode;
using SSSGame.UI;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public class MapRevealFairy : MonoBehaviour
    {
        public float baseAngleSpeed = 180f * 1.5f;   // 50% faster
        public float radiusStep = 225f - 25f;        // reduce gap by 10
        public float angleDecayFactor = 0.0005f;     // how much speed decreases per unit radius
        public int totalCircles = 5;                 // configurable number of circles

        private float currentRadius = 0f;
        private float currentAngle = 0f;
        private int completedCircles = 0;

        private Vector3 origin;                      // starting point offset

        private float lastLogTime = 0f;
        private float logInterval = 2f;
        private bool registered = false;

        void Start()
        {
            // Remember where we were spawned
            origin = transform.position;

            Plugin.Log.LogInfo($"[MapRevealFairy] Starting circular sweep from {origin}...");

            currentRadius = 0f;
            currentAngle = 0f;
            completedCircles = 0;
        }

        void Update()
        {
            // Register once
            if (!registered)
            {
                var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
                if (mapManager != null)
                {
                    mapManager.RegisterExplorer(transform);
                    registered = true;
                    Plugin.Log.LogInfo("[MapRevealFairy] Registered with map manager.");
                }
            }

            // Periodic log
            if (Time.time - lastLogTime > logInterval)
            {
                lastLogTime = Time.time;
                Plugin.Log.LogInfo($"[MapRevealFairy] Pos={transform.position}, Radius={currentRadius}, Angle={currentAngle}, Circles={completedCircles}");
            }

            // Compute dynamic angle speed (slows down as radius grows)
            float angleSpeed = baseAngleSpeed * (1f - angleDecayFactor * currentRadius);
            angleSpeed = Mathf.Max(30f, angleSpeed);

            // Increase angle over time
            currentAngle += angleSpeed * Time.deltaTime;
            if (currentAngle >= 360f)
            {
                currentAngle -= 360f;
                currentRadius += radiusStep;
                completedCircles++;

                // Destroy after N circles
                if (completedCircles >= totalCircles)
                {
                    Plugin.Log.LogInfo("[MapRevealFairy] Completed all circles. Destroying fairy.");
                    Destroy(gameObject);
                    return;
                }
            }

            // Compute position on circle relative to origin
            float rad = currentAngle * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * currentRadius;
            float z = Mathf.Sin(rad) * currentRadius;

            transform.position = origin + new Vector3(x, 0f, z);
        }
    }
}