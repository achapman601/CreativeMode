using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using HarmonyLib;
using SSSGame;
using SSSGame.UI;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace CreativeMode.Patches
{
    [HarmonyPatch(typeof(UIGameMapManager))]
    public static class UIGameMapManagerPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(typeof(UIGameMapManager), "_GetCircleRelative")]
        static bool GetCircleRelativePrefix(ref UIGameMapManager.Circle __result, object[] __args)
        {
            Vector3 pos = (Vector3)__args[1]; // second argument
            __result = new UIGameMapManager.Circle
            {
                Position = new Vector2(pos.x, pos.z),
                Radius = 99999f
            };
            return false;
        }


        private static bool explorerRegistered = false;
        private static float lastRunTime = 0f;

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(UIGameMapManager), "RegisterExplorer")]
        //public static void RegisterExplorerPostfix(UIGameMapManager __instance, Transform exploringTransform)
        //{
        //    Plugin.Log.LogInfo($"[Patch] Explorer registered: {exploringTransform?.name}");
        //    explorerRegistered = true;
        //}


        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIGameMapManager), "_GetCircleRelative")]
        public static void GetCircleRelativePostfix(ref UIGameMapManager.Circle __result)
        {
            // Force a huge exploration bubble
            Plugin.Log.LogInfo("[Patch] Expanding exploration circle radius.");
            __result.Radius = 2000f; // or whatever size you want
        }

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(UIGameMapManager), "Initialize")]
        //public static void InitializePostfix(UIGameMapManager __instance)
        //{
        //    Plugin.Log.LogInfo("[Patch] UIGameMapManager.Initialize called, expanding maxDistance.");

        //    foreach (var f in typeof(UIGameMapManager).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        //    {
        //        Plugin.Log.LogInfo($"Field: {f.Name} ({f.FieldType})");
        //    }

        //    // Try to set maxDistance directly
        //    var field = typeof(UIGameMapManager)
        //        .GetField("maxDistance", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        //    if (field != null)
        //    {
        //        field.SetValue(__instance, 99999f);
        //        Plugin.Log.LogInfo($"[Patch] maxDistance set to {field.GetValue(__instance)}");
        //    }
        //    else
        //    {
        //        Plugin.Log.LogWarning("[Patch] maxDistance field not found! Attempting brute-force…");

        //        // Brute-force: set all float fields to a huge value
        //        foreach (var f in typeof(UIGameMapManager).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        //        {
        //            if (f.FieldType == typeof(float))
        //            {
        //                f.SetValue(__instance, 99999f);
        //                Plugin.Log.LogInfo($"[Patch] Brute-forced {f.Name} to {f.GetValue(__instance)}");
        //            }
        //        }
        //    }
        //}

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(UIGameMapManager), "PingNearbyAreas")]
        //public static void PingNearbyAreasPostfix(UIGameMapManager __instance, Vector2 pingPosition)
        //{
        //    Plugin.Log.LogInfo("[Patch] PingNearbyAreas called, adding spawner pings.");
        //    foreach (var kvp in SpawnerScanner.GetWaypoints())
        //    {
        //        GameObject spawner = kvp.Key;
        //        if (spawner == null) continue;

        //        Vector3 pos = spawner.transform.position;
        //        Vector2 poiPing = new Vector2(pos.x, pos.z);

        //        // Call the private _Ping method
        //        typeof(UIGameMapManager)
        //            .GetMethod("_Ping", BindingFlags.NonPublic | BindingFlags.Instance)
        //            ?.Invoke(__instance, new object[] { poiPing });
        //    }
        //}

        //[HarmonyPostfix]
        //[HarmonyPatch(typeof(UIGameMapManager), "Update")]
        //public static void UpdatePostfix(UIGameMapManager __instance)
        //{
        //    if (!explorerRegistered) return;
        //    if (Time.time - lastRunTime < 2f) return;
        //    lastRunTime = Time.time;

        //    var explorersGetter = AccessTools.Method(typeof(UIGameMapManager), "get__explorers");
        //    var explorers = explorersGetter?.Invoke(__instance, null) as List<UIGameMapManager.Explorer>;
        //    if (explorers == null || explorers.Count == 0) return;

        //    Plugin.Log.LogInfo($"[Patch] Explorers list now has {explorers.Count} entries.");
        //}

        private static float lastLogTime = 0f;
        private static float logInterval = 5f;

        private static float minX = float.MaxValue;
        private static float maxX = float.MinValue;
        private static float minZ = float.MaxValue;
        private static float maxZ = float.MinValue;

        //[HarmonyPostfix]
        //[HarmonyPatch("_ExploreTileBiome")]
        //public static void ExploreTileBiomePostfix(WorldTileData tile, Vector2 pos, float radius, UIGameMapManager.Explorer explorer)
        //{
        //    string name = explorer?.transform?.name ?? "Unknown";

        //    // Update bounds
        //    minX = Mathf.Min(minX, pos.x);
        //    maxX = Mathf.Max(maxX, pos.x);
        //    minZ = Mathf.Min(minZ, pos.y);
        //    maxZ = Mathf.Max(maxZ, pos.y);

        //    // Periodically print bounds
        //    float now = Time.time;
        //    if (now - lastLogTime > logInterval)
        //    {
        //        lastLogTime = now;

        //        Vector2 topLeft = new Vector2(minX, maxZ);
        //        Vector2 topRight = new Vector2(maxX, maxZ);
        //        Vector2 bottomLeft = new Vector2(minX, minZ);
        //        Vector2 bottomRight = new Vector2(maxX, minZ);

        //        Plugin.Log.LogInfo($"[Map Bounds] Top Left: {topLeft}, Top Right: {topRight}, Bottom Left: {bottomLeft}, Bottom Right: {bottomRight}");
        //    }
        //}
    }

    //[HarmonyPostfix]
    //[HarmonyPatch(typeof(UIGameMapManager), "_ProcessExploredTiles")]
    //public static void ProcessExploredTilesPostfix()
    //{
    //    Plugin.Log.LogInfo("[Patch] _ProcessExploredTiles ran.");
    //}
}