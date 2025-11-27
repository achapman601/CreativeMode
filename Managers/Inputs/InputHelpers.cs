using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers.Characters;
using eots.bepinex.mod.Managers.StatusEffects;
using Invector.vCharacterController;
using SSSGame;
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
                var typeAssets = Resources.FindObjectsOfTypeAll<StatusEffectType>();
                foreach (var t in typeAssets)
                    Plugin.Log.LogInfo($"Found StatusEffectType: {t.name}");

            }

            if (Input.GetKeyDown(KeyCode.F6))
            {
                Plugin.Log.LogInfo("GetKeyDown[KeyCode.F6]");
                string statusEffectName = Constants.Creative_StatusEffectType.Effect_ShelteredCave.ToString();
                StatusEffectsHelper.CreativeStatusEffect = StatusEffectFactory.CreateCreativeModeEffect();
            }

            if (Input.GetKeyDown(KeyCode.F7))
            {
                Plugin.Log.LogInfo("GetKeyDown[KeyCode.F7]");

                //StructureHelpers.GetClosestStructure(Globals.Character.transform);
                //StructureHelpers.LogStorageDetailsOfClosestStructure(Globals.Character.transform);
                //var test = StatusEffectFactory.DiscoverAllAttributeConfigs();

                StatusEffectsHelper.DumpCreativeStatusEffect();
            }


            if (Input.GetKeyDown(KeyCode.F8))
            {
                Plugin.Log.LogInfo("GetKeyDown[KeyCode.F8]");
                StatusEffectsHelper.ApplyCreativeStatusEffect(Globals.Character, 1200f);

            }

            if (Input.GetKeyDown(KeyCode.F9))
            {
                //GameMapHelpers.LaunchAFairy(Globals.Character.transform);
                GameMapHelpers.LaunchAFairyRingSet(Globals.Character.transform, 2);
                
            }

            if (Input.GetKeyDown(KeyCode.F10))
                CharacterSurvivalHelper.RefillAll();
        }
    }
}
