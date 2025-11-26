using CreativeMode;
using HarmonyLib;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Patches
{
    // Fires when you press E or otherwise trigger an interaction
    [HarmonyPatch]
    public static class StorageInteraction_Use_Patch
    {    
        static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(SSSGame.StorageInteraction),
                                      "Use",
                                      new Type[] { typeof(SSSGame.InteractionSession) });
        }

        static void Postfix(SSSGame.StorageInteraction __instance, SSSGame.InteractionSession session)
        {
            Plugin.Log.LogInfo("[Patch] StorageInteraction._OnStartSession fired.");
            Plugin.Log.LogInfo($"Session={session}, Container={__instance.Container}");
        }

    }
}
