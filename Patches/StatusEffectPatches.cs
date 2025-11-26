using CreativeMode;
using eots.bepinex.mod.creative.Core;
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

            if (Enum.TryParse(effectName, out Creative_BadStatusEffects badEffect))
            {
                Plugin.Log.LogInfo($"[StatusEffectPrefix]Blocked bad effect: {badEffect}");
                return false;
            }

            return true; // allow normal Apply
        }


        [HarmonyPostfix]
        [HarmonyPatch(typeof(StatusEffectManager), nameof(StatusEffectManager.Apply))]
        static void ApplyPostfix(StatusEffect statusEffect)
        {
            if (statusEffect != null)
            {
                var name = StatusEffectsHelper.SafeGetDisplayName(statusEffect.table);

                StatusEffectsHelper.DescribeEffect(statusEffect);
            }
            else
            {
                Plugin.Log.LogInfo("[StatusEffectApplyPostfix] StatusEffect was null");         
            }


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
