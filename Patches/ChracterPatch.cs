using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Managers;
using eots.bepinex.mod.creative.Managers.Characters;
using HarmonyLib;
using SSSGame;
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
            if (Globals.CharacterPatchWasInitialized) return;
            Globals.CharacterPatchWasInitialized = true;
            
            if (!__instance.IsPlayer() || __instance.GetLocalAuthorityMask() != 1) return;

            Globals.Character = __instance;

            var runeBase = GameObjectFactory.CreateChildTransform(__instance.transform, "EOTS_Creative_Mode");

            if (runeBase.GetComponent<EOTS_InputManager>() == null) runeBase.gameObject.AddComponent<EOTS_InputManager>();
            if (runeBase.GetComponent<Creative_StatusEffectsManager>() == null) runeBase.gameObject.AddComponent<Creative_StatusEffectsManager>();

            GameObjectFactory.SetActiveRecursively(runeBase.gameObject, true);






        }
    }
}