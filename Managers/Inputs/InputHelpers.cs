using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers.Characters;
using eots.bepinex.mod.Managers.StatusEffects;
using Invector.vCharacterController;
using SSSGame;
using SSSGame.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Inputs
{
    internal static class InputHelpers
    {
        public static void FKeyInputs()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                CharacterFinder.ForEach(c =>
                {
                    StatusEffectsHelper.ApplyCreativeStatusEffect(c, 36000f);
                });

            }
            //Plugin.Log.LogInfo("GetKeyDown[KeyCode.F6]");
            //string statusEffectName = Constants.Creative_StatusEffectType.Effect_ShelteredCave.ToString();
            //StatusEffectsHelper.CreativeStatusEffect = StatusEffectFactory.CreateCreativeModeEffect();

            if (Input.GetKeyDown(KeyCode.F6))
            {
                var buildSite = BuildSiteHelpers.FindNearbyBuildSite(Globals.Character.transform);
                BuildSiteHelpers.SimulateHammerBuild(buildSite);
            }

            if (Input.GetKeyDown(KeyCode.F7))
            {
                var buildSite = BuildSiteHelpers.FindNearbyBuildSite(Globals.Character.transform);
                if (buildSite == null) return;

                int currentLayer = buildSite.GetCurrentLayerIndex();
                Plugin.Log.LogInfo($"[HOTKEY] Forcing build completion at layer {currentLayer}");

                // Instantly finish the build
                buildSite.FinishBuild();
            }
      
            if (Input.GetKeyDown(KeyCode.F8))
            {
                Plugin.Log.LogInfo("GetKeyDown[KeyCode.F8]");
                StatusEffectsHelper.ApplyCreativeStatusEffect(Globals.Character, 1200f);

            }

            if (Input.GetKeyDown(KeyCode.F9))
            {
                // Spawns 10 fairies, 10 units apart, orbiting in 30s, no waypoints
                GameMapHelpers.LaunchAFairyRingSet(Globals.Character.transform,rings: 18,radiusStep: 40f,orbitTime: 230f);
            }

            if (Input.GetKeyDown(KeyCode.F10))
                CharacterSurvivalHelper.RefillAll();
        }



    }
}
