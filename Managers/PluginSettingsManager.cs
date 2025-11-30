using BepInEx.Configuration;
using System;
using System.Runtime.InteropServices;
using static eots.bepinex.mod.creative.Core.Constants;
using static SSSGame.CharacterConstants;

namespace eots.bepinex.mod.creative.Managers
{
    public class PluginSettingsManager
    {
        // ----------------------------------------
        // Creative Features
        // ----------------------------------------
        public static ConfigEntry<bool> Toggle_FreeBuild;
        public static ConfigEntry<bool> Toggle_GodMode;
        public static ConfigEntry<bool> Toggle_AutoFillOdinStone;
        public static ConfigEntry<bool> Toggle_RevealMap;

        // ----------------------------------------
        // Creative Buff
        // ----------------------------------------
        public static ConfigEntry<bool> Toggle_ApplyCreativeBuffToPlayers;
        public static ConfigEntry<bool> Toggle_ApplyCreativeBuffToVillagers;
        public static ConfigEntry<float> CreativeBuffDuration;
        public static ConfigEntry<string> CreativeBuffIconName;

        // ----------------------------------------
        // Status Effects Filter
        // ----------------------------------------
        public static ConfigEntry<bool> Toggle_PreventBadStatusEffects;
        public static ConfigEntry<string> BadEffects;

        // ----------------------------------------
        // Base Stat Rates
        // ----------------------------------------
        public static ConfigEntry<float> c_Hunger_Attr;
        public static ConfigEntry<float> c_Thirst_Attr;
        public static ConfigEntry<float> c_Sleep_Attr;

        // ----------------------------------------
        // Resistances / Protections
        // ----------------------------------------
        public static ConfigEntry<float> c_ColdResistance_Attr;
        public static ConfigEntry<float> c_RainProtection_Attr;
        public static ConfigEntry<float> c_WindProtection_Attr;
        public static ConfigEntry<float> c_SnowProtection_Attr;
        public static ConfigEntry<float> c_Armor_Attr;
        public static ConfigEntry<float> c_InjuryChance_Attr;
        public static ConfigEntry<float> c_HealingIncrease_Attr;
        public static ConfigEntry<float> c_DamageTakenIncrease_Attr;
        public static ConfigEntry<float> c_AggresionThreshold_Attr;

        // ----------------------------------------
        // Core Stats
        // ----------------------------------------
        public static ConfigEntry<float> c_Vitality_Attr;
        public static ConfigEntry<float> c_Strength_Attr;
        public static ConfigEntry<float> c_Dexterity_Attr;
        public static ConfigEntry<float> c_Intelligence_Attr;
        public static ConfigEntry<float> c_Stamina_Attr;
        public static ConfigEntry<float> c_StaminaRegen_Attr;
        public static ConfigEntry<float> c_Stun_Attr;
        public static ConfigEntry<float> c_StunRegen_Attr;
        public static ConfigEntry<float> c_ThreatScore_Attr;
        public static ConfigEntry<float> c_HappinessCap_Attr;
        public static ConfigEntry<float> c_HappinessRate_Attr;
        public static ConfigEntry<float> c_Heat_Attr;
        public static ConfigEntry<float> c_Reborn_Attr;
        public static ConfigEntry<float> c_HarvestDiscount_Attr;
        public static ConfigEntry<float> c_CombatDiscount_Attr;
        public static ConfigEntry<float> c_Blessings_Attr;
        public static ConfigEntry<float> c_SprintDiscount_Attr;

        // ----------------------------------------
        // Vital Attributes
        // ----------------------------------------
        public static ConfigEntry<float> c_Health_VAttr;
        public static ConfigEntry<float> c_Energy_VAttr;
        public static ConfigEntry<float> c_Stun_VAttr;
        public static ConfigEntry<float> c_Rest_VAttr;
        public static ConfigEntry<float> c_Age_VAttr;
        public static ConfigEntry<float> c_RavenLeft_VAttr;
        public static ConfigEntry<float> c_Healing_VAttr;
        public static ConfigEntry<float> c_Happiness_VAttr;
        public static ConfigEntry<float> c_Warmth_VAttr;
        public static ConfigEntry<float> c_Water_VAttr;
        public static ConfigEntry<float> c_Food_VAttr;
        public static ConfigEntry<float> c_PetFood_VAttr;
        public static ConfigEntry<float> c_Wetness_VAttr;
        public static ConfigEntry<float> c_Frost_VAttr;

        // ----------------------------------------
        // Expertise (Base Values)
        // ----------------------------------------
        public static ConfigEntry<float> c_StoneExpertise_VAttr;
        public static ConfigEntry<float> c_WoodExpertise_VAttr;
        public static ConfigEntry<float> c_SkinningExpertise_VAttr;
        public static ConfigEntry<float> c_FishingExpertise_VAttr;
        public static ConfigEntry<float> c_BuildingExpertise_VAttr;
        public static ConfigEntry<float> c_RangedCombatExpertise_VAttr;
        public static ConfigEntry<float> c_MeleeCombatExpertise_VAttr;
        public static ConfigEntry<float> c_CraftingExpertise_VAttr;
        public static ConfigEntry<float> c_BlacksmithExpertise_VAttr;
        public static ConfigEntry<float> c_CarpentryExpertise_VAttr;
        public static ConfigEntry<float> c_GatheringExpertise_VAttr;
        public static ConfigEntry<float> c_FirekeepingExpertise_VAttr;
        public static ConfigEntry<float> c_FarmingExpertise_VAttr;
        public static ConfigEntry<float> c_CookingExpertise_VAttr;
        public static ConfigEntry<float> c_ShamanicExpertise_VAttr;

        // ----------------------------------------
        // Experience Multipliers
        // ----------------------------------------
        public static ConfigEntry<float> c_WoodHarvestExpMultiplier_Attr;
        public static ConfigEntry<float> c_StoneHarvestExpMultiplier_Attr;
        public static ConfigEntry<float> c_CraftingExpMultiplier_Attr;
        public static ConfigEntry<float> c_GatheringExpMultiplier_Attr;
        public static ConfigEntry<float> c_BuildingExpMultiplier_Attr;
        public static ConfigEntry<float> c_FirekeepingExpMultiplier_Attr;
        public static ConfigEntry<float> c_HuntingExpMultiplier_Attr;
        public static ConfigEntry<float> c_SkinningExpMultiplier_Attr;
        public static ConfigEntry<float> c_FishingExpMultiplier_Attr;
        public static ConfigEntry<float> c_BlacksmithExpMultiplier_Attr;
        public static ConfigEntry<float> c_CarpentryExpMultiplier_Attr;
        public static ConfigEntry<float> c_FarmingExpMultiplier_Attr;
        public static ConfigEntry<float> c_MeleeCombatExpertiseMultiplier_Attr;
        public static ConfigEntry<float> c_RangedCombatExpertiseMultiplier_Attr;
        public static ConfigEntry<float> c_CookingExpMultiplier_Attr;
        public static ConfigEntry<float> c_ShamanicExpertiseMultiplier_Attr;

        // ----------------------------------------
        // Proficiencies
        // ----------------------------------------
        public static ConfigEntry<float> c_WoodHarvestProf_Attr;
        public static ConfigEntry<float> c_StoneHarvestProf_Attr;
        public static ConfigEntry<float> c_CraftingProf_Attr;
        public static ConfigEntry<float> c_GatheringProf_Attr;
        public static ConfigEntry<float> c_BuildingProf_Attr;
        public static ConfigEntry<float> c_FirekeepingProf_Attr;
        public static ConfigEntry<float> c_HuntingProf_Attr;
        public static ConfigEntry<float> c_SkinningProf_Attr;
        public static ConfigEntry<float> c_FishingProf_Attr;
        public static ConfigEntry<float> c_BlacksmithProf_Attr;
        public static ConfigEntry<float> c_CarpentryProf_Attr;
        public static ConfigEntry<float> c_FarmingProf_Attr;
        public static ConfigEntry<float> c_MeleeCombatProf_Attr;
        public static ConfigEntry<float> c_RangedCombatProf_Attr;
        public static ConfigEntry<float> c_CookingProf_Attr;
        public static ConfigEntry<float> c_ShamanicProf_Attr;

        // ----------------------------------------
        // Movement / Misc
        // ----------------------------------------
        public static ConfigEntry<float> c_MovementMultiplier;
        public static ConfigEntry<float> c_SprintSpeedMultiplier;
        public static ConfigEntry<float> c_LastDamageTime;
        public static ConfigEntry<float> c_BellowsDrive;
        public static ConfigEntry<float> c_CreateItemsDropdownPreferences;
        public static ConfigEntry<float> c_OptionalForCooking;
        public static ConfigEntry<float> c_ForgeHeat_VAttr;
        public static ConfigEntry<float> c_AirIntake_VAttr;
        public static ConfigEntry<float> c_ProfficiencyMultiplier;

        // ----------------------------------------
        // Initialize
        // ----------------------------------------
        public static void Initialize(ConfigFile config)
        {
            // ----------------------------------------
            // Creative
            // ----------------------------------------
            CreativeBuffDuration = config.Bind("01_Creative", "Creative Buff", 300f, "Duration of the buff in seconds");
            CreativeBuffIconName = config.Bind("01_Creative", "Icon Sprite Name", "UIFlat_Icon_flower", "In-game sprite(image) name.\nSee nexusmods Article for a complete list.\nUIFlat_icon_house2, UIFlat_icon_compass");
            Toggle_ApplyCreativeBuffToPlayers = config.Bind("01_Creative", "ApplyCreativeBuffToPlayers", true, "Toggle applying creative buff to players");
            Toggle_ApplyCreativeBuffToVillagers = config.Bind("01_Creative", "ApplyCreativeBuffToVillagers", false, "Toggle applying creative buff to villagers");

            Toggle_FreeBuild = config.Bind("02_Features", "FreeBuild", false, "Allow Free Building");
            Toggle_RevealMap = config.Bind("02_Features", "RevealMap", false, "Sends out Explorers to Reveal the map");
            Toggle_GodMode = config.Bind("02_Features", "God Mode", false, "Enable God Mode (No Damage, Infinite Stamina)");
            Toggle_AutoFillOdinStone = config.Bind("02_Features", "AutoFillOdinStone", false, "Automatically re-fill Odin Stone with blood");
            Toggle_PreventBadStatusEffects = config.Bind("02_Features", "PreventBadStatusEffects", false, "Toggle preventing bad status effects");
            string[] allEffects = Enum.GetNames(typeof(Creative_BadStatusEffects));
            BadEffects = config.Bind("02_Features", "BadEffects", string.Join(",", allEffects), "Comma-separated list of bad status effects to block.");

            // ----------------------------------------
            // Resistances / Protections
            // ----------------------------------------
            c_ColdResistance_Attr = config.Bind("Buff Resistances", "ColdResistance", -1f, "Resistance against cold environments.");
            c_RainProtection_Attr = config.Bind("Buff Resistances", "RainProtection", -1f, "Protection against rain.");
            c_WindProtection_Attr = config.Bind("Buff Resistances", "WindProtection", -1f, "Protection against wind.");
            c_SnowProtection_Attr = config.Bind("Buff Resistances", "SnowProtection", -1f, "Protection against snow.");
            c_Armor_Attr = config.Bind("Buff Resistances", "Armor", -1f, "Armor value.");
            c_InjuryChance_Attr = config.Bind("Buff Resistances", "InjuryChance", -1f, "Chance of injury.");
            c_HealingIncrease_Attr = config.Bind("Buff Resistances", "HealingIncrease", -1f, "Healing increase modifier.");
            c_DamageTakenIncrease_Attr = config.Bind("Buff Resistances", "DamageTakenIncrease", -1f, "Damage taken increase modifier.");
            c_AggresionThreshold_Attr = config.Bind("Buff Resistances", "AggresionThreshold", -1f, "Aggression threshold.");

            c_Hunger_Attr = config.Bind("Buff Base Stats Rates", "Hunger", -1f, "Base hunger drain rate. \n0.5 is like sleeping all the time. 0 = no hunger loss");
            c_Thirst_Attr = config.Bind("Buff Base Stats Rates", "Thirst", -1f, "Base thirst drain rate. \n0.5 is like sleeping all the time. 0 = no thirst loss");
            c_Sleep_Attr = config.Bind("Buff Base Stats Rates", "Sleep", -1f, "Sleep gain rate. \n5 is like sleeping all the time.");

            // ----------------------------------------
            // Core Stats
            // ----------------------------------------
            c_Vitality_Attr = config.Bind("Buff Base Stats", "Vitality", -1f, "Base vitality value.");
            c_Strength_Attr = config.Bind("Buff Base Stats", "Strength", -1f, "Base strength value.");
            c_Dexterity_Attr = config.Bind("Buff Base Stats", "Dexterity", -1f, "Base dexterity value.");
            c_Intelligence_Attr = config.Bind("Buff Base Stats", "Intelligence", -1f, "Base intelligence value.");
            c_Stamina_Attr = config.Bind("Buff Base Stats", "Stamina", -1f, "Base stamina value.");
            c_StaminaRegen_Attr = config.Bind("Buff Base Stats", "StaminaRegen", -1f, "Stamina regeneration rate.");
            c_Stun_Attr = config.Bind("Buff Base Stats", "Stun", -1f, "Stun value.");
            c_StunRegen_Attr = config.Bind("Buff Base Stats", "StunRegen", -1f, "Stun regeneration rate.");
            c_ThreatScore_Attr = config.Bind("Buff Base Stats", "ThreatScore", -1f, "Threat score.");
            c_HappinessCap_Attr = config.Bind("Buff Base Stats", "HappinessCap", -1f, "Maximum happiness cap.");
            c_HappinessRate_Attr = config.Bind("Buff Base Stats", "HappinessRate", -1f, "Rate of happiness gain.");
            c_Heat_Attr = config.Bind("Buff Base Stats", "Heat", -1f, "Heat value.");
            c_Reborn_Attr = config.Bind("Buff Base Stats", "Reborn", -1f, "Reborn attribute.");
            c_HarvestDiscount_Attr = config.Bind("Buff Base Stats", "HarvestDiscount", -1f, "Harvest discount modifier.");
            c_CombatDiscount_Attr = config.Bind("Buff Base Stats", "CombatDiscount", -1f, "Combat discount modifier.");
            c_Blessings_Attr = config.Bind("Buff Base Stats", "Blessings", -1f, "Blessings attribute.");
            c_SprintDiscount_Attr = config.Bind("Buff Base Stats", "SprintDiscount", -1f, "Sprint discount modifier.");

            // ----------------------------------------
            // Vital Attributes
            // ----------------------------------------
            c_Health_VAttr = config.Bind("Buff Vitals", "Health", -1f, "Base health value.");
            c_Energy_VAttr = config.Bind("Buff Vitals", "Energy", -1f, "Base energy value.");
            c_Stun_VAttr = config.Bind("Buff Vitals", "Stun", -1f, "Base stun value.");
            c_Rest_VAttr = config.Bind("Buff Vitals", "Rest", -1f, "Base rest value.");
            c_Age_VAttr = config.Bind("Buff Vitals", "Age", -1f, "Base age value.");
            c_RavenLeft_VAttr = config.Bind("Buff Vitals", "RavenLeft", -1f, "Raven left attribute.");
            c_Healing_VAttr = config.Bind("Buff Vitals", "Healing", -1f, "Healing value.");
            c_Happiness_VAttr = config.Bind("Buff Vitals", "Happiness", -1f, "Happiness value.");
            c_Warmth_VAttr = config.Bind("Buff Vitals", "Warmth", -1f, "Warmth value.");
            c_Water_VAttr = config.Bind("Buff Vitals", "Water", -1f, "Water value.");
            c_Food_VAttr = config.Bind("Buff Vitals", "Food", -1f, "Food value.");
            c_PetFood_VAttr = config.Bind("Buff Vitals", "PetFood", -1f, "Pet food value.");
            c_Wetness_VAttr = config.Bind("Buff Vitals", "Wetness", -1f, "Wetness value.");
            c_Frost_VAttr = config.Bind("Buff Vitals", "Frost", -1f, "Frost value.");

            // ----------------------------------------
            // Expertise (Base Values)
            // ----------------------------------------
            c_StoneExpertise_VAttr = config.Bind("Buff Expertise", "StoneExpertise", -1f, "Base value for stone expertise.");
            c_WoodExpertise_VAttr = config.Bind("Buff Expertise", "WoodExpertise", -1f, "Base value for wood expertise.");
            c_SkinningExpertise_VAttr = config.Bind("Buff Expertise", "SkinningExpertise", -1f, "Base value for skinning expertise.");
            c_FishingExpertise_VAttr = config.Bind("Buff Expertise", "FishingExpertise", -1f, "Base value for fishing expertise.");
            c_BuildingExpertise_VAttr = config.Bind("Buff Expertise", "BuildingExpertise", -1f, "Base value for building expertise.");
            c_RangedCombatExpertise_VAttr = config.Bind("Buff Expertise", "RangedCombatExpertise", -1f, "Base value for ranged combat expertise.");
            c_MeleeCombatExpertise_VAttr = config.Bind("Buff Expertise", "MeleeCombatExpertise", -1f, "Base value for melee combat expertise.");
            c_CraftingExpertise_VAttr = config.Bind("Buff Expertise", "CraftingExpertise", -1f, "Base value for crafting expertise.");
            c_BlacksmithExpertise_VAttr = config.Bind("Buff Expertise", "BlacksmithExpertise", -1f, "Base value for blacksmith expertise.");
            c_CarpentryExpertise_VAttr = config.Bind("Buff Expertise", "CarpentryExpertise", -1f, "Base value for carpentry expertise.");
            c_GatheringExpertise_VAttr = config.Bind("Buff Expertise", "GatheringExpertise", -1f, "Base value for gathering expertise.");
            c_FirekeepingExpertise_VAttr = config.Bind("Buff Expertise", "FirekeepingExpertise", -1f, "Base value for firekeeping expertise.");
            c_FarmingExpertise_VAttr = config.Bind("Buff Expertise", "FarmingExpertise", -1f, "Base value for farming expertise.");
            c_CookingExpertise_VAttr = config.Bind("Buff Expertise", "CookingExpertise", -1f, "Base value for cooking expertise.");
            c_ShamanicExpertise_VAttr = config.Bind("Buff Expertise", "ShamanicExpertise", -1f, "Base value for shamanic expertise.");

            // ----------------------------------------
            // Experience Multipliers
            // ----------------------------------------
            c_WoodHarvestExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "WoodHarvestExpMultiplier", -1f, "Experience gain multiplier for wood harvesting.");
            c_StoneHarvestExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "StoneHarvestExpMultiplier", -1f, "Experience gain multiplier for stone harvesting.");
            c_CraftingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "CraftingExpMultiplier", -1f, "Experience gain multiplier for crafting.");
            c_GatheringExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "GatheringExpMultiplier", -1f, "Experience gain multiplier for general gathering.");
            c_BuildingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "BuildingExpMultiplier", -1f, "Experience gain multiplier for building.");
            c_FirekeepingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "FirekeepingExpMultiplier", -1f, "Experience gain multiplier for firekeeping.");
            c_HuntingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "HuntingExpMultiplier", -1f, "Experience gain multiplier for hunting.");
            c_SkinningExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "SkinningExpMultiplier", -1f, "Experience gain multiplier for skinning.");
            c_FishingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "FishingExpMultiplier", -1f, "Experience gain multiplier for fishing.");
            c_BlacksmithExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "BlacksmithExpMultiplier", -1f, "Experience gain multiplier for blacksmithing.");
            c_CarpentryExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "CarpentryExpMultiplier", -1f, "Experience gain multiplier for carpentry.");
            c_FarmingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "FarmingExpMultiplier", -1f, "Experience gain multiplier for farming.");
            c_MeleeCombatExpertiseMultiplier_Attr = config.Bind("Buff Experience Multipliers", "MeleeCombatExpMultiplier", -1f, "Experience gain multiplier for melee combat expertise.");
            c_RangedCombatExpertiseMultiplier_Attr = config.Bind("Buff Experience Multipliers", "RangedCombatExpMultiplier", -1f, "Experience gain multiplier for ranged combat expertise.");
            c_CookingExpMultiplier_Attr = config.Bind("Buff Experience Multipliers", "CookingExpMultiplier", -1f, "Experience gain multiplier for cooking.");
            c_ShamanicExpertiseMultiplier_Attr = config.Bind("Buff Experience Multipliers", "ShamanicCombatExpMultiplier", -1f, "Experience gain multiplier for shamanic combat expertise.");

            // ----------------------------------------
            // Movement / Misc
            // ----------------------------------------
            c_MovementMultiplier = config.Bind("Buff Villager Movement", "MovementMultiplier", -1f, "Multiplier for villager movement speed.");
            c_SprintSpeedMultiplier = config.Bind("Buff Movement", "SprintSpeedMultiplier", -1f, "Multiplier for sprint speed.");
            c_LastDamageTime = config.Bind("Buff Misc", "LastDamageTime", -1f, "Last damage time attribute.");
            c_BellowsDrive = config.Bind("Buff Misc", "BellowsDrive", -1f, "Bellows drive attribute.");
            c_CreateItemsDropdownPreferences = config.Bind("Buff Misc", "CreateItemsDropdownPreferences", -1f, "Create items dropdown preferences.");
            c_OptionalForCooking = config.Bind("Buff Misc", "OptionalForCooking", -1f, "Optional for cooking attribute.");
            c_ForgeHeat_VAttr = config.Bind("Buff Misc", "ForgeHeat", -1f, "Forge heat value.");
            c_AirIntake_VAttr = config.Bind("Buff Misc", "AirIntake", -1f, "Air intake value.");
            c_ProfficiencyMultiplier = config.Bind("Buff Misc", "ProfficiencyMultiplier", -1f, "Proficiency multiplier.");

            // ----------------------------------------
            // Proficiencies
            // ----------------------------------------
            c_WoodHarvestProf_Attr = config.Bind("Buff Proficiencies", "WoodHarvest", -1f, "Wood harvesting proficiency.");
            c_StoneHarvestProf_Attr = config.Bind("Buff Proficiencies", "StoneHarvest", -1f, "Stone harvesting proficiency.");
            c_CraftingProf_Attr = config.Bind("Buff Proficiencies", "Crafting", -1f, "Crafting proficiency.");
            c_GatheringProf_Attr = config.Bind("Buff Proficiencies", "Gathering", -1f, "Gathering proficiency.");
            c_BuildingProf_Attr = config.Bind("Buff Proficiencies", "Building", -1f, "Building proficiency.");
            c_FirekeepingProf_Attr = config.Bind("Buff Proficiencies", "Firekeeping", -1f, "Firekeeping proficiency.");
            c_HuntingProf_Attr = config.Bind("Buff Proficiencies", "Hunting", -1f, "Hunting proficiency.");
            c_SkinningProf_Attr = config.Bind("Buff Proficiencies", "Skinning", -1f, "Skinning proficiency.");
            c_FishingProf_Attr = config.Bind("Buff Proficiencies", "Fishing", -1f, "Fishing proficiency.");
            c_BlacksmithProf_Attr = config.Bind("Buff Proficiencies", "Blacksmith", -1f, "Blacksmith proficiency.");
            c_CarpentryProf_Attr = config.Bind("Buff Proficiencies", "Carpentry", -1f, "Carpentry proficiency.");
            c_FarmingProf_Attr = config.Bind("Buff Proficiencies", "Farming", -1f, "Farming proficiency.");
            c_MeleeCombatProf_Attr = config.Bind("Buff Proficiencies", "MeleeCombat", -1f, "Melee combat proficiency.");
            c_RangedCombatProf_Attr = config.Bind("Buff Proficiencies", "RangedCombat", -1f, "Ranged combat proficiency.");
            c_CookingProf_Attr = config.Bind("Buff Proficiencies", "Cooking", -1f, "Cooking proficiency.");
            c_ShamanicProf_Attr = config.Bind("Buff Proficiencies", "Shamanic", -1f, "Shamanic proficiency.");
        }
    }
}
