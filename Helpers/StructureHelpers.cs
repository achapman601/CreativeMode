using CreativeMode;
using SandSailorStudio.Storage;
using SSSGame;
using SSSGame.Network;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace eots.bepinex.mod.creative.Helpers
{
    internal class StructureHelpers
    {
        public static void LogStorageDetailsOfClosestStructure(Transform playerTransform, float maxDistance = 30.48f)
        {
            var targets = GetClosestStructures(playerTransform, maxDistance);
            if (targets.Count == 0)
            {
                Plugin.Log.LogInfo("No structure found within range.");
                return;
            }

            var storageSerializables = targets[0].GetAllStorageSerializables();
            Plugin.Log.LogInfo($"-- StorageSerializables ({storageSerializables?.Count ?? 0}) --");

            int index = 0;
            foreach (var ss in storageSerializables)
            {
                var type = ss.GetType();
                Plugin.Log.LogInfo($"Runtime type: {type.FullName}");

                // Dump all public properties
                foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
                {
                    try
                    {
                        var value = prop.GetValue(ss, null);
                        Plugin.Log.LogInfo($"    {prop.Name} = {value}");
                    }
                    catch { }
                }
            }

        }

        public static void LogNearbyResources(Transform origin, float distance = 100f)
        {
            // Find all ResourceObjects in the scene
            var tempResourceList = GameObject.FindObjectsOfType<ResourceObject>();

            // Order by distance from origin
            var orderedResources = tempResourceList
                .Select(resource => new
                {
                    Resource = resource,
                    Dist = Vector3.Distance(origin.position, resource.transform.position)
                })
                .Where(x => x.Dist <= distance)
                .OrderBy(x => x.Dist);

            // Log each resource name with its distance
            foreach (var entry in orderedResources)
            {
                Plugin.Log.LogInfo($"Resource: {entry.Resource.GetName()} at distance {entry.Dist:F2}");
            }
        }

        /// <summary>
        /// Finds the closest ResourceObjects to the given origin, logs them, and returns the list.
        /// </summary>
        public static List<ResourceObject> GetClosestResources(Transform origin, float distance = 100f, int count = 20)
        {
            var tempResourceList = GameObject.FindObjectsOfType<ResourceObject>();

            var orderedResources = tempResourceList
                .Select(resource => new
                {
                    Resource = resource,
                    Dist = Vector3.Distance(origin.position, resource.transform.position)
                })
                .Where(x => x.Dist <= distance)
                .OrderBy(x => x.Dist)
                .Take(count)
                .ToList();

            // Log each resource with its distance
            foreach (var entry in orderedResources)
            {
                Plugin.Log.LogInfo($"Resource: {entry.Resource.GetName()} at distance {entry.Dist:F2}");
            }

            // Return the actual ResourceObjects (not destroyed!)
            return orderedResources.Select(x => x.Resource).ToList();
        }

        /// <summary>
        /// Finds the closest ResourceObjects, logs them, and returns their parent/root GameObjects.
        /// </summary>
        public static List<GameObject> GetClosestResourceParents(Transform origin, float distance = 100f, int count = 20)
        {
            var tempResourceList = GameObject.FindObjectsOfType<ResourceObject>();

            var orderedResources = tempResourceList
                .Select(resource => new
                {
                    Resource = resource,
                    Dist = Vector3.Distance(origin.position, resource.transform.position),
                    Parent = resource.transform.root.gameObject // root parent
                })
                .Where(x => x.Dist <= distance)
                .OrderBy(x => x.Dist)
                .Take(count)
                .ToList();

            // Log each resource and its parent
            foreach (var entry in orderedResources)
            {
                Plugin.Log.LogInfo(
                    $"Resource: {entry.Resource.GetName()} | Parent: {entry.Parent.name} | Distance: {entry.Dist:F2}"
                );
            }

            // Return the list of parent GameObjects
            return orderedResources.Select(x => x.Parent).ToList();
        }

        public static List<GameObject> GetClosestGameObjects(Transform origin,float maxDistance = 100f,int count = 20,float minDistance = 3.5f)
        {
            // Find all GameObjects in the scene
            var allObjects = Object.FindObjectsOfType<GameObject>();

            var orderedObjects = allObjects
                .Select(go => new
                {
                    Obj = go,
                    Dist = Vector3.Distance(origin.position, go.transform.position)
                })
                .Where(x =>
                    x.Dist >= minDistance &&
                    x.Dist <= maxDistance &&
                    !x.Obj.name.Contains("Aska") // filter out player object
                )
                .OrderBy(x => x.Dist)
                .Take(count)
                .ToList();

            // Log each object with its distance and keyword check
            foreach (var entry in orderedObjects)
            {
                string name = entry.Obj.name;
                string keywordFlag = "";

                // Check for POI keywords
                if (name.ToLower().Contains("spawn") || name.ToLower().Contains("spawner"))
                {
                    keywordFlag = " [SPAWNER]";
                }
                else if (name.ToLower().Contains("den") || name.ToLower().Contains("poi"))
                {
                    keywordFlag = " [POINT OF INTEREST]";
                }

                Plugin.Log.LogInfo($"GameObject: {name} at distance {entry.Dist:F2}{keywordFlag}");

                // Optional: log attached components for deeper inspection
                var components = entry.Obj.GetComponents<Component>();
                foreach (var comp in components)
                {
                    Plugin.Log.LogInfo($"   -> Component: {comp.GetType().Name}");
                }
            }

            // Return the list of GameObjects
            return orderedObjects.Select(x => x.Obj).ToList();
        }

        public static List<GameObject> FindPOIs()
        {
            // Keywords to search for
            string[] keywords = { "den", "shipwreck", "spawn", "spawner", "smoke" };

            // Find all GameObjects in the scene
            var allObjects = Object.FindObjectsOfType<GameObject>();

            // Filter by keyword match OR PlayerWaypoint component
            var poiObjects = allObjects
                .Where(go =>
                    keywords.Any(k => go.name.ToLower().Contains(k)) ||
                    go.GetComponent<PlayerWaypoint>() != null
                )
                .ToList();

            // Log details for each POI
            foreach (var obj in poiObjects)
            {
                Plugin.Log.LogInfo($"POI Found: {obj.name}");
                Plugin.Log.LogInfo($"   Position: {obj.transform.position}");

                // SAFE: log type names only, no casting
                var components = obj.GetComponents<Component>();
                foreach (var comp in components)
                {
                    if (comp != null)
                    {
                        Plugin.Log.LogInfo($"   -> Component: {comp.GetType().Name}");
                    }
                    else
                    {
                        Plugin.Log.LogInfo("   -> Component: <null>");
                    }
                }

                // SAFE: iterate children without casting
                foreach (Transform child in obj.transform)
                {
                    Plugin.Log.LogInfo($"   Child: {child.gameObject.name}");
                }
            }

            return poiObjects;
        }

        public static Dictionary<string, int> GetSpawnerCounts()
        {
            // Find all GameObjects in the scene
            var allObjects = Object.FindObjectsOfType<GameObject>();

            // Filter by name containing "spawner"
            var spawnerObjects = allObjects
                .Where(go => go.name.ToLower().Contains("spawner"))
                .ToList();

            // Group by name and count
            var spawnerCounts = spawnerObjects
                .GroupBy(go => go.name)
                .ToDictionary(g => g.Key, g => g.Count());

            // Log results
            Plugin.Log.LogInfo($"Found {spawnerCounts.Count} unique spawner types:");
            foreach (var kvp in spawnerCounts.OrderBy(k => k.Key))
            {
                Plugin.Log.LogInfo($"   -> {kvp.Key}: {kvp.Value} instances");
            }

            return spawnerCounts;
        }




        public static List<GameObject> FindSpawners()
        {
            // Find all GameObjects in the scene
            var allObjects = Object.FindObjectsOfType<GameObject>();

            // Filter by name containing "spawner"
            var spawnerObjects = allObjects
                .Where(go => go.name.ToLower().Contains("spawner"))
                .ToList();

            // Log details for each spawner
            foreach (var obj in spawnerObjects)
            {
                Plugin.Log.LogInfo($"Spawner Found: {obj.name}");
                Plugin.Log.LogInfo($"   Position: {obj.transform.position}");

                // SAFE: log type names only, no casting
                var components = obj.GetComponents<Component>();
                foreach (var comp in components)
                {
                    if (comp != null)
                    {
                        Plugin.Log.LogInfo($"   -> Component: {comp.GetType().Name}");
                    }
                    else
                    {
                        Plugin.Log.LogInfo("   -> Component: <null>");
                    }
                }

                // SAFE: iterate children without casting
                foreach (Transform child in obj.transform)
                {
                    Plugin.Log.LogInfo($"   Child: {child.gameObject.name}");
                }
            }

            return spawnerObjects;
        }





        /// <summary>
        /// Destroys all ResourceObjects in the provided list.
        /// </summary>
        public static void DestroyResources(List<GameObject> resources)
        {
            foreach (var resource in resources)
            {
                Plugin.Log.LogInfo($"Destroying Resource: {resource.gameObject.name}");
                Object.Destroy(resource);
            }
        }



        public static List<Structure> GetClosestStructures(Transform playerTransform, float maxDistance = 10.0f)
        {
            Structure[] allStructures = GameObject.FindObjectsOfType<Structure>();
            List<Structure> closestStructures = new List<Structure>();
            float closestDist = float.MaxValue;

            Plugin.Log.LogInfo($"Found {allStructures.Length} structures in the scene.");

            foreach (var s in allStructures)
            {
                if (s == null) continue;

                float dist = Vector3.Distance(playerTransform.position, s.transform.position);
                if (dist < closestDist && dist <= maxDistance)
                {
                    closestDist = dist;
                    closestStructures.Add(s);
                }
                Plugin.Log.LogInfo($"Structure '{s.name}' at distance {dist:F2} meters.");
            }

            return closestStructures;
        }
    }
}