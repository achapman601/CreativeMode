using CreativeMode;
using eots.bepinex.mod.creative.Core;
using HarmonyLib;
using SSSGame.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Patches
{
    [HarmonyPatch(typeof(MapMenu))]
    public static class MapMenuPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(MapMenu.OnActivate))]
        public static void OnActivatePrefix(MapMenu __instance)
        {
            Plugin.Log.LogInfo("[MapMenuPatch] OnActivatePrefix called.");
            Globals.waypointPrefab ??= __instance.waypointPrefab;
        }
    }
}
