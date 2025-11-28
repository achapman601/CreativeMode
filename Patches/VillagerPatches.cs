using CreativeMode;
using HarmonyLib;
using SandSailorStudio.Attributes;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Patches
{
    internal class VillagerPatches
    {
        [HarmonyPatch(typeof(ProficiencyPanel), nameof(ProficiencyPanel.SetExpMultiplier))]
        public class ProficiencyPanelPatch
        {
            [HarmonyPrefix]
            public static bool Prefix(object expMultiplier)
            {

                if (expMultiplier is Property prop)
                {
                    //// Use non-generic GetValue
                    //float original = (float)prop.GetValue();
                    //prop.SetValue(100f);
                    //Plugin.Log.LogInfo($"[Player Panel] Forced attr {prop.id} from {original} to {(float)prop.GetValue()}x.");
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

                float original = value;
                value = 100f; // To set them ALL to max proficiency
                Plugin.Log.LogInfo($"[Villager] Proficiency id={id}, original={original}, new={value}");

                return true;
            }
        }
    }
}
