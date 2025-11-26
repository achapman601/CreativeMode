using CreativeMode;
using eots.bepinex.mod.creative.Managers;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using SandSailorStudio.Attributes;
using SandSailorStudio.Inventory;
using SSSGame;
using System.Reflection;
using UnityEngine;

namespace eots.bepinex.mod.creative.Patches
{
    [HarmonyPatch]
    public static class CreativeModePatches
    {
        private static bool isCreativeEnabled => PluginSettingsManager.Toggle_FreeBuild.Value;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(NodeTemplate), "Configure")]
        private static void Configure_Postfix(NodeTemplate __instance)
        {
            if (!isCreativeEnabled || __instance == null)
                return;

            __instance.blueprintConditionsRules = new Il2CppSystem.Collections.Generic.List<BlueprintConditionsRule>();
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(NodeTemplate), "FillManifest")]
        private static void FillManifest_Postfix(NodeTemplate __instance, ref ItemManifest manifest)
        {
            if (!isCreativeEnabled || __instance == null)
                return;

            manifest.Clear();
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(ItemManifestContainer), "GetManifest")]
        private static void GetManifest_Postfix(ItemManifestContainer __instance, ref ItemManifest __result)
        {
            if (!isCreativeEnabled)
                return;

            var inventory = __instance._inventory;
            var farmCrop = inventory?.Owner.GetComponentInParent<FarmCrop>();
            bool isCrop = farmCrop != null && farmCrop.gameObject.name.Contains("_Crop");

            if (!isCrop)
            {
                __result.Clear();
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerBuilder), "get_BuildPlacement")]
        private static void GetBuildPlacement_Postfix(PlayerBuilder __instance, ref Placement __result)
        {
            if (!isCreativeEnabled || __instance == null || __result == null)
                return;

            if (__instance.CurrentState == PlayerBuilder.State.PLACEMENT)
            {
                __result.Validity = PlacementValidity.VALID;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(PlayerBuilder), "set_BuildPlacement")]
        private static void SetBuildPlacement_Postfix(PlayerBuilder __instance, Placement value)
        {
            if (!isCreativeEnabled || __instance == null || value == null)
                return;

            if (__instance.CurrentState == PlayerBuilder.State.PLACEMENT)
            {
                value.Validity = PlacementValidity.VALID;
            }
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(DynamicDimensionsPlacementTool), "_ValidateFootprint")]
        [HarmonyPatch(new Type[] { typeof(LayerMask) })]
        private static void ValidateFootprint_Postfix(ref bool __result)
        {
            if (isCreativeEnabled)
            {
                __result = true;
            }
        }

        [HarmonyPatch(typeof(ProficiencyPanel), nameof(ProficiencyPanel.SetExpMultiplier))]
        public class ProficiencyPanelPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(object expMultiplier)
            {
                if (!isCreativeEnabled) return false;

                if (expMultiplier is Property prop)
                {
                    // Use non-generic GetValue
                    float original = (float)prop.GetValue();
                    prop.SetValue(PluginSettingsManager.Multipliers_Experience.Value);
                    Plugin.Log.LogInfo($"[Player Panel] Forced attr {prop.id} from {original} to {(float)prop.GetValue()}x.");
                }
                return true;
            }

        }

        // Patch for villagers’ proficiency changes
        [HarmonyPatch(typeof(Villager), "_OnProficiencyLevelChanged")]
        public class VillagerProficiencyPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(ref int id, ref float value)
            {
                if (!isCreativeEnabled) return false;

                float original = value;
                value = 100f; // To set them ALL to max proficiency
                Plugin.Log.LogInfo($"[Villager] Proficiency id={id}, original={original}, new={value}");

                return true;
            }
        }
  

    }
}
