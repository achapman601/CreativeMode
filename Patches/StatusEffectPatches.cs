using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Managers;
using eots.bepinex.mod.Managers.StatusEffects;
using HarmonyLib;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static eots.bepinex.mod.creative.Core.Constants;
using static SSSGame.StatusEffectModifierTable;

namespace eots.bepinex.mod.creative.Patches
{

    [HarmonyPatch(typeof(StatusEffectManager))]
    public class StatusEffectPatches
    {


        [HarmonyPrefix]
        [HarmonyPatch(typeof(StatusEffectManager), nameof(StatusEffectManager.Apply))]
        static bool Prefix(StatusEffectManager __instance, StatusEffect statusEffect)
        {
            if (statusEffect == null || statusEffect.table == null)
                return true;

            string effectName = statusEffect.table.ToString().Split(' ')[0];

            // Compare against config list
            if (PluginSettingsManager.BadEffects.Value.Contains(effectName))
            {
                Plugin.Log.LogInfo($"[StatusEffectPrefix] Blocked bad effect: {effectName}");
                return false; // block
            }

            return true; // allow normal Apply
        }



        [HarmonyPostfix]
        [HarmonyPatch(typeof(StatusEffectManager), nameof(StatusEffectManager.Apply))]
        static void ApplyPostfix(StatusEffect statusEffect)
        {
            if (statusEffect == null)
            {
                Plugin.Log.LogInfo("[StatusEffectApplyPostfix] StatusEffect was null");
                return;
            }

            var table = statusEffect.table;
            if (table == null)
            {
                //Plugin.Log.LogWarning("[StatusEffectApplyPostfix] StatusEffect had no table.");
                return;
            }

            var displayName = StatusEffectsHelper.SafeGetDisplayName(table);
            //Plugin.Log.LogInfo($"[StatusEffectApplyPostfix] Applied status effect: {table.name} ({displayName})");

            // Optionally dump attributes for debugging
            //if (table.attrElements != null && table.attrElements.Count > 0)
            //{
            //    foreach (var el in table.attrElements)
            //    {
            //        if (el?.targetAttribute != null)
            //        {
            //            float value = el.modifier?.Value ?? 0f;
            //            Plugin.Log.LogInfo($"   - {el.targetAttribute.GetName()} = {value}");
            //        }
            //    }
            //}
        }



        //[HarmonyPostfix]
        //[HarmonyPatch(nameof(StatusEffectManager.Remove))]
        //static void RemovePostfix(StatusEffect statusEffect)
        //{
        //    if (statusEffect != null)
        //    {
        //        Plugin.Log.LogInfo($"StatusEffect REMOVED: {statusEffect}");
        //    }
        //}

        //[HarmonyPostfix]
        //[HarmonyPatch(nameof(StatusEffectManager.AddImmunity))]
        //static void AddImmunityPostfix(List<StatusEffectModifierTable> sfList)
        //{
        //    foreach (var sf in sfList)
        //    {
        //        Plugin.Log.LogInfo($"[IMMUNITY ADDED] {sf}");
        //    }
        //}

        //[HarmonyPostfix]
        //[HarmonyPatch(nameof(StatusEffectManager.RemoveAllPersistent))]
        //static void RemoveAllPersistentPostfix()
        //{
        //    Plugin.Log.LogInfo("[REMOVE ALL] Persistent effects cleared");
        //}
    }
}
