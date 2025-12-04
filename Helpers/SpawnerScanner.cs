using CreativeMode;
using eots.bepinex.mod.creative.Core;
using Il2CppInterop.Runtime;
using SSSGame;
using SSSGame.AI;
using SSSGame.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class SpawnerScanner
    {
        // Registry: type name -> list of spawner records
        private static readonly Dictionary<string, List<SpawnerRecord>> spawnerRegistry = new();

        // Registry: spawner GameObject -> waypoint marker (deduplication)
        private static readonly Dictionary<GameObject, GameObject> spawnerWaypoints = new();

        // Master list of unique spawner prefab names
        private static readonly HashSet<string> uniqueSpawnerNames = new();

        public static IReadOnlyDictionary<GameObject, GameObject> GetWaypoints()
        {
            return spawnerWaypoints;
        }

        private static readonly Dictionary<string, bool> pointOfInterestToggles = new Dictionary<string, bool>
     {
         { "AlphaSpawner", true },
         { "BabyCrawlerDen", true },
         { "BabyCrawlerDenSpawner", true },
         { "BossSpawner", true },
         { "CrawlerDen", true },
         { "CrawlerDenSpawner", true },
         { "DenSpawner", true },
         { "DraugarsDen", true },
         { "Follower Population", false },
         { "Follower Population (1)", false },
         { "Follower Population (2)", false },
         { "Follower Population (3)", false },
         { "Follower Population (4)", false },
         { "FollowerDen", true },
         { "Habitat_Deer(Clone)", false },
         { "Habitat_SkeletonsSwordSmall(Clone)", true },
         { "Habitat_Smolkr(Clone)", false },
         { "Habitat_Wisps(Clone)", false },
         { "HabitatBear(Clone)", false },
         { "InvasionManager", false },
         { "SkeletonDen", true },
         { "VillagerSpawner", true },
         { "WightDen", true },
         { "WightPopulation", true },
         { "WightPopulationBig", true },
         { "WolfDen", true }
     };

        // Spawner record holds name + position
        public class SpawnerRecord
        {
            public string Name { get; }
            public Vector3 Position { get; }

            public SpawnerRecord(string name, Vector3 position)
            {
                Name = name;
                Position = position;
            }

            public override string ToString()
            {
                return $"{Name} at ({Position.x:F2}, {Position.y:F2}, {Position.z:F2})";
            }
        }

        // All spawner-related component types (expand as needed)
        private static readonly Type[] spawnerTypes = new Type[]
        {
            typeof(CreatureSpawner),
            typeof(NetworkDenSpawner),
            typeof(VillagerSpawner),
        };

        /// <summary>
        /// Scan the scene for all spawner components and update registry
        /// </summary>
        public static void Scan()
        {
            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager == null)
            {
                Plugin.Log.LogWarning("[SpawnerSpatialFilter] No UIGameMapManager found. Cannot register explorers.");
                return;
            }

            foreach (var type in spawnerTypes)
            {
                var il2cppType = Il2CppType.From(type);
                var found = UnityEngine.Object.FindObjectsOfType(il2cppType, true);

                if (!spawnerRegistry.ContainsKey(type.Name))
                    spawnerRegistry[type.Name] = new List<SpawnerRecord>();

                foreach (var obj in found)
                {
                    var component = obj.TryCast<Component>();
                    if (component == null) continue;

                    GameObject go = component.gameObject;
                    if (go == null) continue;

                    string name = go.name;
                    Vector3 pos = go.transform.position;

                    // Add to master list of unique names
                    uniqueSpawnerNames.Add(name);

                    // Deduplication check
                    bool exists = spawnerRegistry[type.Name]
                        .Any(r => r.Name == name && Vector3.Distance(r.Position, pos) < 0.1f);

                    if (!exists)
                    {

                        if (pointOfInterestToggles.ContainsKey(name) && pointOfInterestToggles[name])
                        {
                            spawnerRegistry[type.Name].Add(new SpawnerRecord(name, pos));
                            Plugin.Log.LogInfo($"New {type.Name}, {name} at ({pos.x:F2}, {pos.y:F2}, {pos.z:F2})");
                            AttachWaypoint(name, go);

                        }
                    }
                }
            }

            Plugin.Log.LogInfo("Spawner scan complete.");
        }

        private static void AttachWaypoint(string name, GameObject spawner)
        {
            if (Globals.waypointPrefab == null) return;

            if (spawnerWaypoints.ContainsKey(spawner))
                return; // already has a waypoint

            var waypoint = GameObject.Instantiate(Globals.waypointPrefab, spawner.transform.position, Quaternion.identity);
            if (waypoint._worldObjectiveMarker != null)
            {
                waypoint._worldObjectiveMarker.CustomName = name;
                waypoint._worldObjectiveMarker.color = Color.green;
            }

            spawnerWaypoints[spawner] = waypoint.gameObject;
            Plugin.Log.LogInfo($"Waypoint attached to {name} at ({spawner.transform.position.x:F2}, {spawner.transform.position.y:F2}, {spawner.transform.position.z:F2})");
        }

        public static void LogCounts()
        {
            Plugin.Log.LogInfo("=== Spawner Counts ===");
            foreach (var kvp in spawnerRegistry.OrderBy(k => k.Key))
            {
                Plugin.Log.LogInfo($"{kvp.Key}: {kvp.Value.Count}");
            }

            int total = spawnerRegistry.Values.Sum(list => list.Count);
            Plugin.Log.LogInfo($"Total spawners: {total}");
        }

        public static void LogAllSpawners()
        {
            Plugin.Log.LogInfo("=== Master Spawner List ===");
            foreach (var kvp in spawnerRegistry.OrderBy(k => k.Key))
            {
                Plugin.Log.LogInfo($"{kvp.Key}:");
                foreach (var record in kvp.Value)
                {
                    Plugin.Log.LogInfo($"  - {record}");
                }
            }
        }

        public static void LogUniqueSpawnerNames()
        {
            Plugin.Log.LogInfo("=== Unique Spawner Prefab Names ===");
            foreach (var name in uniqueSpawnerNames.OrderBy(n => n))
            {
                Plugin.Log.LogInfo($"  - {name}");
            }
            Plugin.Log.LogInfo($"Total unique prefab names: {uniqueSpawnerNames.Count}");
        }

        public static void LogPointOfInterestToggles()
        {
            Plugin.Log.LogInfo("=== Point of Interest Toggles ===");
            foreach (var kvp in pointOfInterestToggles.OrderBy(k => k.Key))
            {
                Plugin.Log.LogInfo($"{kvp.Key}: {(kvp.Value ? "ENABLED" : "DISABLED")}");
            }
        }

        public static void ClearWaypoints()
        {
            foreach (var wp in spawnerWaypoints.Values)
            {
                if (wp != null)
                    UnityEngine.Object.Destroy(wp);
            }
            spawnerWaypoints.Clear();
            Plugin.Log.LogInfo("All waypoints cleared.");
        }
    }
}