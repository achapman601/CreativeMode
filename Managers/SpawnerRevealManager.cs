using CreativeMode;
using eots.bepinex.mod.creative.Managers.Characters;
using SSSGame.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class SpawnerQuickRevealManager
    {
        private static Queue<GameObject> spawnerQueue = new Queue<GameObject>();
        private static HashSet<string> revealedSpawnerTypes = new HashSet<string>();

        /// <summary>
        /// Build a queue of unique spawner types (skip resource spawners with 20+ instances).
        /// </summary>
        public static void BuildUniqueSpawnerQueue()
        {
            spawnerQueue.Clear();
            revealedSpawnerTypes.Clear();

            var allObjects = Object.FindObjectsOfType<GameObject>();

            var grouped = allObjects
                .Where(go => go.name.ToLower().Contains("spawner"))
                .GroupBy(go => go.name);

            foreach (var group in grouped)
            {
                int count = group.Count();
                //if (count >= 20)
                //{
                //    Plugin.Log.LogInfo($"Skipping {group.Key} ({count} instances) as resource spawner.");
                //    continue;
                //}

                // Only enqueue one representative of each type
                var spawner = group.First();
                spawnerQueue.Enqueue(spawner);
                Plugin.Log.LogInfo($"Queued unique spawner type: {group.Key}");
            }

            Plugin.Log.LogInfo($"Unique spawner queue built. Total queued: {spawnerQueue.Count}");
        }

        public static void RevealNextSpawner(float radiusStep = 200f, float orbitTime = 5f)
        {
            if (spawnerQueue.Count == 0)
            {
                Plugin.Log.LogInfo("No spawners left to reveal.");
                return;
            }

            var spawner = spawnerQueue.Dequeue();
            string typeName = spawner.name;

            if (revealedSpawnerTypes.Contains(typeName))
            {
                Plugin.Log.LogInfo($"Spawner type {typeName} already revealed, skipping.");
                return;
            }

            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager == null)
            {
                Plugin.Log.LogWarning("[SpawnerQuickRevealManager] No UIGameMapManager found. Cannot register explorers.");
                return;
            }

            Vector3 origin = spawner.transform.position;
            Plugin.Log.LogInfo($"Quick reveal spawner: {typeName} at {origin}");

            // Center fairy (static, no orbit)
            SpawnFairy(mapManager, typeName, origin, 0f, 0f, 90f);

            // Ring fairy (orbit around center)
            SpawnFairy(mapManager, typeName, origin, radiusStep, orbitTime, 90f);

            revealedSpawnerTypes.Add(typeName);
        }

        private static void SpawnFairy(
            UIGameMapManager mapManager,
            string spawnerName,
            Vector3 origin,
            float radius,
            float orbitTime,
            float startAngleDeg)
        {
            GameObject fairyObj = new GameObject($"QuickRevealFairy_{spawnerName}_r{radius}");
            var fairy = fairyObj.AddComponent<MapRevealFairy>();

            fairy.origin = origin;
            fairy.radius = radius;
            fairy.orbitTime = orbitTime;
            fairy.startAngleDeg = startAngleDeg;

            // Place directly at the correct starting position
            Vector3 startPos = origin + (radius > 0f ? new Vector3(0f, 0f, radius) : Vector3.zero);
            fairyObj.transform.position = startPos;

            mapManager.RegisterExplorer(fairyObj.transform);
            Plugin.Log.LogInfo($"   Fairy spawned for {spawnerName} at {startPos}, radius {radius}");
        }
    }
}