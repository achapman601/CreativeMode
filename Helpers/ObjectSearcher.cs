using CreativeMode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace eots.bepinex.mod.creative.Helpers
{
    public static class ObjectSearcher
    {
        public static List<GameObject> FindSubcomponentSpawners()
        {
            // Search all GameObjects in the scene, including inactive ones
            var results = Object.FindObjectsOfType<GameObject>(true)
                .Where(go => go.name.Contains("SubcomponentSpawner"))
                .ToList();

            if (results.Count == 0)
            {
                Plugin.Log.LogInfo("No objects found with name containing 'SubcomponentSpawner'.");
            }
            else
            {
                Plugin.Log.LogInfo($"Found {results.Count} SubcomponentSpawner objects:");
                foreach (var obj in results)
                {
                    Vector3 pos = obj.transform.position;
                    Plugin.Log.LogInfo($"{obj.name} at position ({pos.x:F2}, {pos.y:F2}, {pos.z:F2})");
                }
            }

            return results;
        }
    }

}
