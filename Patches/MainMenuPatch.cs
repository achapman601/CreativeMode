using eots.bepinex.mod.creative.Core;
using HarmonyLib;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Patches
{
    [HarmonyPatch(typeof(MainMenu))]
    public class MainMenuPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(MainMenu.OnActivate))]
        public static void OnActivatePostfix(MainMenu __instance)
        {
            //System.Plugin.Log.LogInfo("MainMenuPatch: OnActivate");

            Globals.CharacterPatchWasInitialized = false;
            //System.Plugin.Log.LogInfo("MainMenuPatch: Reset CharacterPatchWasInitialized");

            Globals.OnMainMenu?.Invoke();

            Globals.coroutineHelper ??= GameObjectFactory.CreatePersistentHelper<CoroutineHelper>();
        }
    }
}
