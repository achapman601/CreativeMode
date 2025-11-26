using CreativeMode;
using SandSailorStudio.Storage;
using SSSGame;
using System.Reflection;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    internal class StructureHelpers
    {
        public static void LogStorageDetailsOfClosestStructure(Transform playerTransform, float maxDistance = 30.48f)
        {
            var target = GetClosestStructure(playerTransform, maxDistance);
            if (target == null)
            {
                Plugin.Log.LogInfo("No structure found within range.");
                return;
            }

            var storageSerializables = target.GetAllStorageSerializables();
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

        public static Structure GetClosestStructure(Transform playerTransform, float maxDistance = 30.48f)
        {
            Structure[] allStructures = GameObject.FindObjectsOfType<Structure>();
            Structure closest = null;
            float closestDist = float.MaxValue;

            foreach (var s in allStructures)
            {
                if (s == null) continue;

                float dist = Vector3.Distance(playerTransform.position, s.transform.position);
                if (dist < closestDist && dist <= maxDistance)
                {
                    closestDist = dist;
                    closest = s;
                }
                Plugin.Log.LogInfo($"Structure '{s.name}' at distance {dist:F2} meters.");
            }

            return closest;
        }
    }
}