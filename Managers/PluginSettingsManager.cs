using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eots.bepinex.mod.creative.Managers
{
    public class PluginSettingsManager
    {
        //Toggles for Enable / Disable
        public static ConfigEntry<bool> Toggle_FreeBuild;


        //Modifier values
        public static ConfigEntry<float> Multipliers_Experience;



        public static void Initialize(ConfigFile config)
        {
            Toggle_FreeBuild = config.Bind("Toggles", "FreeBuild", true, "No cost buildings, All blueprints unlocked.");

            Multipliers_Experience = config.Bind("Multipliers", "Experience", 1000.0f, "1 is OFF : Experience gained X Rate (10 = 10xFaster)");

        }
    }
}
