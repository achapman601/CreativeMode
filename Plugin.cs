using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using CreativeMode.Patches;
using eots.bepinex.mod;
using eots.bepinex.mod.Core;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers;
using eots.bepinex.mod.creative.Managers.Characters;
using eots.bepinex.mod.creative.Patches;
using eots.bepinex.mod.Managers.StatusEffects;
using HarmonyLib;
using HarmonyLib.Tools;
using Il2CppInterop.Runtime.Injection;
using SandSailorStudio.WorldGen;
using SSSGame;
using SSSGame.UI;
using System;
using System.Reflection;
using BaseContainerPanel = SSSGame.BaseContainerPanel;

namespace CreativeMode
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log;

        public override void Load()
        {
            Log = base.Log;
            HarmonyFileLog.Enabled = true;

            PluginSettingsManager.Initialize(Config);

            try { InjectHelperClasses(); }
            catch (Exception ex) { Plugin.Log.LogError("InjectHelperClasses failed: " + ex); }

            try { ApplyHarmonyPatches(); }
            catch (Exception ex) { Plugin.Log.LogError("ApplyHarmonyPatches failed: " + ex); }

        }

        /// <summary>
        /// Here we inject the classes before anything else loads so they can
        /// be used in patches etc.
        /// </summary>
        private static void InjectHelperClasses()
        {
            ClassInjector.RegisterTypeInIl2Cpp<CoroutineHelper>();
            ClassInjector.RegisterTypeInIl2Cpp<EOTS_InputManager>();
            ClassInjector.RegisterTypeInIl2Cpp<Creative_StatusEffectsManager>();
            ClassInjector.RegisterTypeInIl2Cpp<SceneWatcherManager>();
            ClassInjector.RegisterTypeInIl2Cpp<MapRevealFairy>();
            ClassInjector.RegisterTypeInIl2Cpp<SpawnerSpatialFilter.BatchRunner>();

        }



        /// <summary>
        /// These are the Harmony Patches that are applied to the game.
        /// </summary>
        private void ApplyHarmonyPatches()
        {
            //ReflectionHelper.DumpMethods(typeof(BaseContainerPanel));
            //ReflectionHelper.DumpMethods(typeof(InteractionSession));
            //ReflectionHelper.DumpMethods(typeof(InteractionConfiguration));
            //ReflectionHelper.DumpMethods(typeof(Interaction));
            //ReflectionHelper.DumpMethods(typeof(UIGameMapManager));
            //ReflectionHelper.DumpMethods(typeof(WorldDataMap));
            //ReflectionHelper.DumpMethods(typeof(WorldTile));


            Harmony.CreateAndPatchAll(typeof(CharacterPatch));
            Harmony.CreateAndPatchAll(typeof(CreativeModePatches));
            Harmony.CreateAndPatchAll(typeof(StorageInteractionPatch));
            Harmony.CreateAndPatchAll(typeof(StatusEffectPatches));
            Harmony.CreateAndPatchAll(typeof(MapMenuPatch));
            Harmony.CreateAndPatchAll(typeof(MainMenuPatch));

            Harmony.CreateAndPatchAll(typeof(UIGameMapManagerPatch));
            //Harmony.CreateAndPatchAll(typeof(StorageInteraction_Start_Patch));

            //Experimental Patches
            //Harmony.CreateAndPatchAll(typeof(NetworkHittablePatch));
            //TODO - Add options later. for now everything is on.
            //TryPatch(typeof(SettingsMenuPatchV2));

            //Using Reflection to find all the methods in a class
        }
       
    }

}
