using CreativeMode;
using eots.bepinex.mod.creative.Core;
using SSSGame.Network;
using SSSGame.UI;
using System.Reflection;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public class MapRevealFairy : MonoBehaviour
    {
        public float radius;
        public Vector3 origin;
        public float orbitTime = 20f;
        public float startAngleDeg = 90f;
        public bool addMarker = true;

        private bool registered;
        private PlayerWaypoint fairyWaypoint;

        void Start()
        {
            if (addMarker && Globals.waypointPrefab != null)
            {
                fairyWaypoint = GameObject.Instantiate(Globals.waypointPrefab);
                if (fairyWaypoint._worldObjectiveMarker != null)
                {
                    fairyWaypoint._worldObjectiveMarker.CustomName = "Fairy";
                    fairyWaypoint._worldObjectiveMarker.color = Color.green;
                }
            }

            Vector3 initialPos = origin + (radius > 0f ? new Vector3(0f, 0f, radius) : Vector3.zero);
            transform.position = initialPos;
            if (fairyWaypoint != null) fairyWaypoint.gameObject.transform.position = initialPos;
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


                    //      typeof(UIGameMapManager)
                    //.GetMethod("_Ping", BindingFlags.NonPublic | BindingFlags.Instance)
                    //?.Invoke(mapManager, new object[] { transform.position });
                }
            }

            if (orbitTime <= 0f || radius <= 0f)
            {
                if (fairyWaypoint != null) fairyWaypoint.gameObject.transform.position = transform.position;
                return;
            }

            float angleSpeed = 360f / orbitTime;
            float angle = startAngleDeg + angleSpeed * Time.time;
            float rad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(rad) * radius;
            float z = Mathf.Sin(rad) * radius;

            Vector3 newPos = origin + new Vector3(x, 0f, z);
            transform.position = newPos;
            if (fairyWaypoint != null) fairyWaypoint.gameObject.transform.position = newPos;
        }

        public static void Ping(UIGameMapManager manager, Vector2 pos)
        {
            var method = typeof(UIGameMapManager)
                .GetMethod("_Ping", BindingFlags.NonPublic | BindingFlags.Instance);

            method?.Invoke(manager, new object[] { pos });
        }


        void OnDestroy()
        {
            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager != null)
            {
                mapManager.UnregisterExplorer(transform);
            }

            if (fairyWaypoint != null)
            {
                Destroy(fairyWaypoint.gameObject);
            }
        }
    }
}