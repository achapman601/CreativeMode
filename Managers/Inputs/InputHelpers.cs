using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers.Characters;
using eots.bepinex.mod.Managers.StatusEffects;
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
            if (Input.GetKeyDown(KeyCode.F6))
            {
                StructureHelpers.LogStorageDetailsOfClosestStructure(Globals.Character.transform);
            }

            if (Input.GetKeyDown(KeyCode.F7))
            {
                StatusEffectsHelper.LogActiveStatusEffects(Globals.Character);
            }

            if (Input.GetKeyDown(KeyCode.F8))
            {
                GameMapHelpers.LaunchAFairy(Globals.Character.transform);
            }

            if (Input.GetKeyDown(KeyCode.F9))
            {
            }

            if (Input.GetKeyDown(KeyCode.F10))
                CharacterSurvivalHelper.RefillAll();
        }
    }
}
