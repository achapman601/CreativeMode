using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Managers.Characters;
using SandSailorStudio.Game;
using SSSGame.AI;
using SSSGame.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using static SSSGame.ModularBuilding;
using Object = UnityEngine.Object;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class SpawnerSpatialFilter
    {
        private static Queue<GameObject> spawnerQueue = new Queue<GameObject>();
        private static HashSet<string> revealedSpawners = new HashSet<string>();

        public static string GeneratePseudoName(Transform t)
        {
            // Example: "Cube_(1.0,2.0,3.0)"
            return $"{t.name}_({t.position.x:F1},{t.position.y:F1},{t.position.z:F1})";
        }

        private static readonly HashSet<string> masterSpawnerNames = new HashSet<string>();

        public static void BuildClusteredSpawnerQueue(float clusterRadiusMeters = 100f)
        {
            spawnerQueue.Clear();

            var allSpawners = Object.FindObjectsOfType<GameObject>(true)
                .Where(go => go.name.EndsWith("Spawner"))
                .ToList();

            List<List<GameObject>> clusters = new List<List<GameObject>>();

            foreach (var spawner in allSpawners)
            {
                Vector3 pos = spawner.transform.position;
                var cluster = clusters.FirstOrDefault(c =>
                    c.Any(existing => Vector3.Distance(existing.transform.position, pos) < clusterRadiusMeters));

                if (cluster != null)
                {
                    cluster.Add(spawner);
                }
                else
                {
                    clusters.Add(new List<GameObject> { spawner });
                }
            }

            for (int i = 0; i < clusters.Count; i++)
            {
                string names = string.Join(", ", clusters[i].Select(s => s.name));
                Plugin.Log.LogInfo($"Cluster {i + 1}: {names} ({clusters[i].Count} spawners)");
            }

            foreach (var cluster in clusters)
            {
                var representative = cluster[0];
                string spawnerName = representative.name;

                // Only add if it's new
                if (masterSpawnerNames.Add(spawnerName))
                {
                    Plugin.Log.LogInfo($"New unique spawner discovered: {spawnerName}");
                }

                if (!revealedSpawners.Contains(spawnerName))
                {
                    spawnerQueue.Enqueue(representative);
                }
            }

            Plugin.Log.LogInfo($"Clustered spawner queue built. {clusters.Count} clusters from {allSpawners.Count} spawners.");
            Plugin.Log.LogInfo($"Master list now contains {masterSpawnerNames.Count} unique spawners.");
        }

        public static List<GameObject> FindMarkersAndLakes()
        {
            // Search all GameObjects in the scene, including inactive ones
            var results = Object.FindObjectsOfType<GameObject>(true)
                .Where(go => go.name.Contains("Marker") || go.name.Contains("Lake"))
                .ToList();

            // Log results
            if (results.Count == 0)
            {
                Plugin.Log.LogInfo("No objects found with name containing 'Marker' or 'Lake'.");
            }
            else
            {
                Plugin.Log.LogInfo($"Found {results.Count} objects:");
                foreach (var obj in results)
                {
                    Plugin.Log.LogInfo(obj.name);
                }
            }

            return results;
        }

        public static void LogMasterSpawnerList()
        {
            if (masterSpawnerNames.Count == 0)
            {
                Plugin.Log.LogInfo("Master spawner list is currently empty.");
                return;
            }

            Plugin.Log.LogInfo("=== Master Spawner List ===");
            foreach (var name in masterSpawnerNames)
            {
                Plugin.Log.LogInfo(name);
            }
            Plugin.Log.LogInfo($"Total unique spawners: {masterSpawnerNames.Count}");
        }


        public static void RevealNextSpawner(float radiusStep = 150f, float orbitTime = 5f, bool addMarker = false)
        {
            if (spawnerQueue.Count == 0)
            {
                Plugin.Log.LogInfo("No spawners left to reveal.");
                return;
            }

            var spawner = spawnerQueue.Dequeue();
            var psuedoName = GeneratePseudoName(spawner.transform);
            if (revealedSpawners.Contains(psuedoName))
            {
                Plugin.Log.LogInfo($"Spawner {psuedoName} already revealed, skipping.");
                return;
            }

            if (Globals.Character != null && Globals.Character.transform != null)
            {
                float distance = Vector3.Distance(spawner.transform.position, Globals.Character.transform.position);
                Plugin.Log.LogInfo($"{psuedoName} is {distance:F2} units away from the player.");
            }


            revealedSpawners.Add(psuedoName);
            Vector3 origin = spawner.transform.position;

            //Plugin.Log.LogInfo($"Quick reveal cluster representative: {psuedoName} at {origin}");


            // Center fairy
            SpawnFairy(psuedoName, origin, 0f, 0.5f, 90f, false);

            // Default: one ring
            SpawnFairy(psuedoName, origin, radiusStep, orbitTime, 90f, addMarker);
        }

        /// <summary>
        /// Scan a custom location with multiple rings, spawning them in batches of 5.
        /// </summary>
        public static void ScanLocationInBatches(Vector3 location, int totalRings = 20, int batchSize = 5, float radiusStep = 200f, float orbitTime = 5f, bool addMarker = true)
        {
            var runner = new GameObject("BatchRunner").AddComponent<BatchRunner>();
            runner.StartBatch(location, totalRings, batchSize, radiusStep, orbitTime, addMarker);
        }

        private static void SpawnFairy(
            string spawnerName,
            Vector3 origin,
            float radius,
            float orbitTime,
            float startAngleDeg,
            bool addMarker)
        {

            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager == null)
            {
                Plugin.Log.LogWarning("[SpawnerSpatialFilter] No UIGameMapManager found. Cannot register explorers.");
                return;
            }

            GameObject fairyObj = new GameObject($"QuickRevealFairy_{spawnerName}_r{radius}");
            var fairy = fairyObj.AddComponent<MapRevealFairy>();

            fairy.origin = origin;
            fairy.radius = radius;
            fairy.orbitTime = orbitTime;
            fairy.startAngleDeg = startAngleDeg;
            fairy.addMarker = addMarker;

            Vector3 startPos = origin + (radius > 0f ? new Vector3(0f, 0f, radius) : Vector3.zero);
            fairyObj.transform.position = startPos;

            mapManager.RegisterExplorer(fairyObj.transform);
            Plugin.Log.LogInfo($"   Fairy spawned for {spawnerName} at {startPos}, radius {radius}, marker {(addMarker ? "enabled" : "disabled")}");

            float lifetime = orbitTime > 0f ? orbitTime : 5f;
            Object.Destroy(fairyObj, lifetime);
        }

        /// <summary>
        /// Helper MonoBehaviour to run coroutines for batch spawning.
        /// </summary>
        public class BatchRunner : MonoBehaviour
        {
            public void StartBatch(Vector3 location, int totalRings, int batchSize, float radiusStep, float orbitTime, bool addMarker)
            {
               Globals.coroutineHelper.StartCoroutineHelper(SpawnBatches(location, totalRings, batchSize, radiusStep, orbitTime, addMarker));
            }

            private System.Collections.IEnumerator SpawnBatches(Vector3 location, int totalRings, int batchSize, float radiusStep, float orbitTime, bool addMarker)
            {
                int spawned = 0;

                while (spawned < totalRings)
                {
                    int ringsThisBatch = Mathf.Min(batchSize, totalRings - spawned);

                    for (int i = 1; i <= ringsThisBatch; i++)
                    {
                        float radius = radiusStep * (spawned + i);
                        SpawnFairy("CustomScan", location, radius, orbitTime, 90f, addMarker);
                    }

                    spawned += ringsThisBatch;

                    // Wait until current batch expires before spawning next
                    yield return new WaitForSeconds(orbitTime);
                }

                Destroy(gameObject); // cleanup runner
            }
        }

       

    }
}