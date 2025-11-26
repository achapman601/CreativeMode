using CreativeMode;
using HarmonyLib;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Patches
{
    public class BaseContainerPanel
    {
        [HarmonyPostfix]
        [HarmonyPatch(typeof(BaseContainerPanel), "Refresh")]
        public static void Postfix(BaseContainerPanel __instance)
        {
            Plugin.Log.LogInfo("[Patch] BaseContainerPanel.Refresh fired.");

            // Example: if the panel has a summon button field
            var buttonField = __instance.GetType().GetField("summonButton",
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

            if (buttonField != null)
            {
                var button = buttonField.GetValue(__instance) as UnityEngine.UI.Button;
                if (button != null)
                {
                    button.interactable = true; // force enabled
                    Plugin.Log.LogInfo("[Patch] Summon button forced enabled.");
                }
            }
        }
    }
}
