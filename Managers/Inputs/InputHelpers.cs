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
                CharacterFinder.ForEach(c =>
                {
                    StatusEffectsHelper.ApplyCreativeStatusEffect(c, 36000f);
                });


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

                var closestStructures = StructureHelpers.GetClosestStructures(Globals.Character.transform);

                if (closestStructures != null && closestStructures.Count > 0    )
                {
                    foreach (var closestStructure in closestStructures)
                    {
                        if (closestStructure.name.Contains("Hearthstone"))
                        {
                            Plugin.Log.LogInfo("Found HearthstoneCore structure nearby.");
                        }
                        else
                        {
                            Plugin.Log.LogInfo("Closest structure is not a HearthstoneCore.");
                        }
                    }
                }
                //StructureHelpers.LogStorageDetailsOfClosestStructure(Globals.Character.transform);
                //var test = StatusEffectFactory.DiscoverAllAttributeConfigs();
                //StatusEffectsHelper.DumpCreativeStatusEffect();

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
