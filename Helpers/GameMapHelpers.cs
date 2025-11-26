using CreativeMode;
using eots.bepinex.mod.creative.Managers.Characters;
using SSSGame.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    public class GameMapHelpers
    {
        public static void LaunchAFairy(Transform transform = null)
        {
            if (transform == null)
            {
                Plugin.Log.LogInfo("[GameMapHelpers] LaunchAFairy called with null transform; no action taken.");
                return;
            }
            GameObject fairyObj = new GameObject("MapRevealFairy");
            var fairy = fairyObj.AddComponent<MapRevealFairy>();
            fairyObj.transform.position = transform != null ? transform.position : new Vector3(0f, 0f, 0f);
            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager != null)
            {
                mapManager.RegisterExplorer(fairyObj.transform);
                Plugin.Log.LogInfo("[CharacterPatch] Explorer registered: MapRevealFairy at origin");
            }   
        }

        public static void LaunchAFairyRingSet(Transform center, int rings = 5, float radiusStep = 200f)
        {
            if (center == null)
            {
                Plugin.Log.LogWarning("[GameMapHelpers] LaunchAFairyRingSet called with null center.");
                return;
            }

            for (int i = 1; i <= rings; i++)
            {
                float radius = i * radiusStep;

                GameObject fairyObj = new GameObject($"MapRevealFairy_Ring{i}");
                var fairy = fairyObj.AddComponent<MapRevealFairy>();
                fairy.origin = center.position;
                fairy.radius = radius;

                fairyObj.transform.position = center.position + new Vector3(radius, 0f, 0f);

                var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
                if (mapManager != null)
                {
                    mapManager.RegisterExplorer(fairyObj.transform);
                    Plugin.Log.LogInfo($"[CharacterPatch] Explorer registered: MapRevealFairy ring {i} at radius {radius}");
                }
            }
        }
    }
}
