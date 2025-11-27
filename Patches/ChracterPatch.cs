using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Managers;
using eots.bepinex.mod.creative.Managers.Characters;
using eots.bepinex.mod.Managers.StatusEffects;
using HarmonyLib;
using SSSGame;
using SSSGame.Combat;
using SSSGame.UI;
using UnityEngine;

namespace eots.bepinex.mod.creative.Patches
{
    [HarmonyPatch(typeof(Character))]
    public class CharacterPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(Character.Spawned))]
        public static void Spawned(Character __instance)
        {

            Plugin.Log.LogInfo($"[Spawned] {__instance.name} (IsPlayer={__instance.IsPlayer()})");

            if (StatusEffectsHelper.CreativeStatusEffect == null)
                StatusEffectsHelper.CreativeStatusEffect = StatusEffectFactory.CreateCreativeModeEffect();

            StatusEffectsHelper.ApplyCreativeStatusEffect(__instance, 1200f);

            if (Globals.CharacterPatchWasInitialized) return;
            
            if (!__instance.IsPlayer() || __instance.GetLocalAuthorityMask() != 1) return;

            Globals.Character = __instance;

            var runeBase = GameObjectFactory.CreateChildTransform(Globals.Character.transform, "EOTS_Creative_Mode");

            if (runeBase.GetComponent<EOTS_InputManager>() == null) runeBase.gameObject.AddComponent<EOTS_InputManager>();
            if (runeBase.GetComponent<Creative_StatusEffectsManager>() == null) runeBase.gameObject.AddComponent<Creative_StatusEffectsManager>();

            GameObjectFactory.SetActiveRecursively(runeBase.gameObject, true);

            Globals.CharacterPatchWasInitialized = true;
            Plugin.Log.LogInfo($"[Spawned] {__instance.name} Attaching components completed)");

        }

        [HarmonyPostfix]
        [HarmonyPatch(nameof(Character.TakeDamage))]
        public static void TakeDamagePostfix(Character __instance, DamageData damage, object __state)
        {
            Plugin.Log.LogInfo($"[TakeDamagePostfix] Character.Spawned called for {__instance.name} (IsPlayer={__instance.IsPlayer()})");

            Plugin.Log.LogInfo($"Damage.baseDamage       : {damage.baseDamage}");
            Plugin.Log.LogInfo($"Damage.damageMultiplier : {damage.damageMultiplier}");
            Plugin.Log.LogInfo($"Damage.damageFlags      : {damage.damageFlags}");
            CharacterSurvivalHelper.RefillAll(__instance);
        }

            [HarmonyPrefix]
        [HarmonyPatch(nameof(Character.DrainStamina))]
        public static bool DrainStaminaPrefix(Character __instance, ref float value, DrainStaminaUsage usage)
        {
            if (__instance.IsPlayer())
            {
                value *= 0;
            }
            else if (__instance.Faction == Faction.Vikings)
            {
                value *= 0;
            }
            return true;
        }

    
    }
}