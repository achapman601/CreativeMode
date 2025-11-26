using eots.bepinex.mod.creative.Core;
using HarmonyLib;
using SSSGame;
using SSSGame.UI;
using System.Collections.Generic;
using UnityEngine;

namespace CreativeMode.Patches
{
    [HarmonyPatch(typeof(UIGameMapManager))]
    public static class UIGameMapManagerPatch
    {
        private static bool explorerRegistered = false;
        private static float lastRunTime = 0f;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIGameMapManager), "RegisterExplorer")]
        public static void RegisterExplorerPostfix(UIGameMapManager __instance, Transform exploringTransform)
        {
            Plugin.Log.LogInfo($"[Patch] Explorer registered: {exploringTransform?.name}");
            explorerRegistered = true;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIGameMapManager), "Update")]
        public static void UpdatePostfix(UIGameMapManager __instance)
        {
            if (!explorerRegistered) return;
            if (Time.time - lastRunTime < 2f) return;
            lastRunTime = Time.time;

            var explorersGetter = AccessTools.Method(typeof(UIGameMapManager), "get__explorers");
            var explorers = explorersGetter?.Invoke(__instance, null) as List<UIGameMapManager.Explorer>;
            if (explorers == null || explorers.Count == 0) return;

            Plugin.Log.LogInfo($"[Patch] Explorers list now has {explorers.Count} entries.");
        }

        private static float lastLogTime = 0f;
        private static float logInterval = 5f;

        private static float minX = float.MaxValue;
        private static float maxX = float.MinValue;
        private static float minZ = float.MaxValue;
        private static float maxZ = float.MinValue;

        [HarmonyPostfix]
        [HarmonyPatch("_ExploreTileBiome")]
        public static void ExploreTileBiomePostfix(WorldTileData tile, Vector2 pos, float radius, UIGameMapManager.Explorer explorer)
        {
            //string name = explorer?.transform?.name ?? "Unknown";

            //// Update bounds
            //minX = Mathf.Min(minX, pos.x);
            //maxX = Mathf.Max(maxX, pos.x);
            //minZ = Mathf.Min(minZ, pos.y);
            //maxZ = Mathf.Max(maxZ, pos.y);

            //// Log each exploration
            ////Plugin.Log.LogInfo($"[Patch] Exploring tile at {pos} with radius {radius}, explorer={name}");

            //// Periodically print bounds
            //float now = Time.time;
            //if (now - lastLogTime > logInterval)
            //{
            //    lastLogTime = now;

            //    Vector2 topLeft = new Vector2(minX, maxZ);
            //    Vector2 topRight = new Vector2(maxX, maxZ);
            //    Vector2 bottomLeft = new Vector2(minX, minZ);
            //    Vector2 bottomRight = new Vector2(maxX, minZ);

            //    Plugin.Log.LogInfo($"[Map Bounds] Top Left: {topLeft}, Top Right: {topRight}, Bottom Left: {bottomLeft}, Bottom Right: {bottomRight}");
            //}
        }
    }

    //[HarmonyPostfix]
    //[HarmonyPatch(typeof(UIGameMapManager), "_ProcessExploredTiles")]
    //public static void ProcessExploredTilesPostfix()
    //{
    //    Plugin.Log.LogInfo("[Patch] _ProcessExploredTiles ran.");
    //}
}
