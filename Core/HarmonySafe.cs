using CreativeMode;
using HarmonyLib;
using System;
using System.Reflection;

namespace eots.bepinex.mod.creative.Core
{
    public static class HarmonySafe
    {
        public static void TryPatch(Harmony harmony,
                                    Type targetType,
                                    string methodName,
                                    Type[] paramTypes,
                                    MethodInfo prefix = null,
                                    MethodInfo postfix = null,
                                    MethodInfo transpiler = null)
        {
            try
            {
                var method = AccessTools.Method(targetType, methodName, paramTypes);
                if (method == null)
                {
                    Plugin.Log.LogWarning($"[Patch] Skipped: {targetType.FullName}.{methodName} — not found.");
                    return;
                }

                var prefixHm = prefix != null ? new HarmonyMethod(prefix) : null;
                var postfixHm = postfix != null ? new HarmonyMethod(postfix) : null;
                var transpilerHm = transpiler != null ? new HarmonyMethod(transpiler) : null;

                harmony.Patch(method, prefixHm, postfixHm, transpilerHm);
                Plugin.Log.LogInfo($"[Patch] Applied: {targetType.FullName}.{methodName}");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"[Patch] Failed: {targetType.FullName}.{methodName} — {ex.Message}");
            }
        }
    }
}