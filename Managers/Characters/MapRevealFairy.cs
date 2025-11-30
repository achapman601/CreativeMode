using CreativeMode;
using eots.bepinex.mod.creative.Core;
using SSSGame.Network;
using SSSGame.UI;
using UnityEngine;
using UnityEngine.VFX;
using Random = UnityEngine.Random;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public class MapRevealFairy : MonoBehaviour
    {
        public float radius;
        public Vector3 origin;
        public float orbitTime = 60f;

        private float currentAngle = 90f;   // start facing north (+Z axis)
        private bool registered = false;

        private PlayerWaypoint fairyWaypoint;

        // Noise parameters (unique per fairy)
        private float noiseSeed;
        private float noiseStrength;
        private float noiseFrequency;

        void Start()
        {
            Plugin.Log.LogInfo($"[MapRevealFairy] Starting circle at radius {radius} from {origin}...");

            // Randomize noise per fairy
            noiseSeed = Random.Range(0f, 1000f);
            noiseStrength = Random.Range(2f, 6f);
            noiseFrequency = Random.Range(1f, 3f);

            // Instantiate waypoint prefab
            if (Globals.waypointPrefab != null)
            {
                fairyWaypoint = GameObject.Instantiate(Globals.waypointPrefab);

                if (fairyWaypoint.waypointVFX != null)
                    fairyWaypoint.waypointVFX.SetVector4("Color", Color.green);

                if (fairyWaypoint._worldObjectiveMarker != null)
                {
                    fairyWaypoint._worldObjectiveMarker.CustomName = "Fairy";
                    fairyWaypoint._worldObjectiveMarker.color = Color.green;
                }

                fairyWaypoint.gameObject.transform.position = origin;
            }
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

            float angleSpeed = 360f / orbitTime;
            currentAngle += angleSpeed * Time.deltaTime;

            if (currentAngle >= 360f)
            {
                Plugin.Log.LogInfo($"[MapRevealFairy] Completed circle at radius {radius}. Destroying fairy.");
                if (fairyWaypoint != null) Destroy(fairyWaypoint.gameObject);
                Destroy(gameObject);
                return;
            }

            float rad = currentAngle * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * radius;
            float z = Mathf.Sin(rad) * radius;

            // Add random zig-zag noise
            x += Mathf.Sin(Time.time * noiseFrequency + noiseSeed) * noiseStrength;
            z += Mathf.Cos(Time.time * noiseFrequency + noiseSeed) * noiseStrength;

            Vector3 newPos = origin + new Vector3(x, 0f, z);
            transform.position = newPos;

            if (fairyWaypoint != null)
                fairyWaypoint.gameObject.transform.position = newPos;
        }
    }
}