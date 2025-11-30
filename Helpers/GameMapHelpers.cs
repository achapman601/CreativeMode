using CreativeMode;
using eots.bepinex.mod.creative.Managers.Characters;
using SSSGame.UI;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    public class GameMapHelpers
    {
        public static void LaunchAFairyRingSet(
            Transform center,
            int rings = 5,
            float radiusStep = 200f,
            float orbitTime = 60f)
        {
            if (center == null)
            {
                Plugin.Log.LogWarning("[GameMapHelpers] LaunchAFairyRingSet called with null center.");
                return;
            }

            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager == null)
            {
                Plugin.Log.LogWarning("[GameMapHelpers] No UIGameMapManager found. Cannot register explorers.");
                return;
            }

            // No clamp: spawn exactly 'rings' fairies
            for (int i = 1; i <= rings; i++)
            {
                float radius = i * radiusStep;

                GameObject fairyObj = new GameObject($"MapRevealFairy_Ring{i}");
                var fairy = fairyObj.AddComponent<MapRevealFairy>();

                fairy.origin = center.position;
                fairy.radius = radius;
                fairy.orbitTime = orbitTime;   // configurable orbit time

                fairyObj.transform.position = center.position + new Vector3(radius, 0f, 0f);

                mapManager.RegisterExplorer(fairyObj.transform);
                Plugin.Log.LogInfo($"[CharacterPatch] Explorer registered: MapRevealFairy ring {i} at radius {radius}");
            }
        }
    }
}