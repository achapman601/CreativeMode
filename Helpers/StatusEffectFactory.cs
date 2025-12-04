using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers;
using eots.bepinex.mod.Managers.StatusEffects;
using SandSailorStudio.Attributes;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityStandardAssets.Vehicles.Ball;
using static eots.bepinex.mod.creative.Core.Constants;

public static class StatusEffectFactory
{

    public static StatusEffect CreateCreativeModeEffect()
    {
        //Plugin.Log.LogInfo("[StatusEffectFactory] Creating Creative Mode effect...");

        var table = ScriptableObject.CreateInstance<StatusEffectModifierTable>();
        SpriteHelpers.LoadAllSprites();

        var newIcon = SpriteHelpers.FetchSprite(PluginSettingsManager.CreativeBuffIconName.Value);

        if (newIcon == null)
        {
            Plugin.Log.LogWarning("[StatusEffectFactory] Creative Mode icon not found, using default.");
            newIcon = SpriteHelpers.FetchSprite("UIFlat_Icon_flower");
        }
        table.id = SSSGame.CharacterConstants.c_HousingPoints_Attr;
        table.maxStacks = 1;
        table.stackingBehavior = StatusEffectModifierTable.StackingBehaviour.Independent;
        table.icon = newIcon;
        table.iconColor = Color.green;
        table.textColor = Color.white;

        table.localizedName = "Creative Mode";
        table.name = "Creative Mode";
        table.localizedDescription = "In Creative Mode, you are free from all restrictions.";
        table.messageTextAdded = "Creative Mode applied!";
        table.messageTextRemoved = "Creative Mode removed!";
        table.effectType = StatusEffectTypeCache.Get(StatusEffectTypeEnum.Buff);

        table.attrElements = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable.AttributeElement>();
        table.vattrElements = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable.VariableAttributeElement>();
        table.CureList = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable>();

        // Collect all attributes you want to add
        var attributesToAdd = new List<(int id, float value)>
{
    // Base Stat Rates
    (CharacterConstants.c_Hunger_Attr, PluginSettingsManager.c_Hunger_Attr.Value),
    (CharacterConstants.c_Thirst_Attr, PluginSettingsManager.c_Thirst_Attr.Value),
    (CharacterConstants.c_Sleep_Attr, PluginSettingsManager.c_Sleep_Attr.Value),

    // Resistances / Protections
    (CharacterConstants.c_ColdResistance_Attr, PluginSettingsManager.c_ColdResistance_Attr.Value),
    (CharacterConstants.c_RainProtection_Attr, PluginSettingsManager.c_RainProtection_Attr.Value),
    (CharacterConstants.c_WindProtection_Attr, PluginSettingsManager.c_WindProtection_Attr.Value),
    (CharacterConstants.c_SnowProtection_Attr, PluginSettingsManager.c_SnowProtection_Attr.Value),
    (CharacterConstants.c_Armor_Attr, PluginSettingsManager.c_Armor_Attr.Value),
    (CharacterConstants.c_InjuryChance_Attr, PluginSettingsManager.c_InjuryChance_Attr.Value),
    (CharacterConstants.c_HealingIncrease_Attr, PluginSettingsManager.c_HealingIncrease_Attr.Value),
    (CharacterConstants.c_DamageTakenIncrease_Attr, PluginSettingsManager.c_DamageTakenIncrease_Attr.Value),
    (CharacterConstants.c_AggresionThreshold_Attr, PluginSettingsManager.c_AggresionThreshold_Attr.Value),

    // Core Stats
    (CharacterConstants.c_Vitality_Attr, PluginSettingsManager.c_Vitality_Attr.Value),
    (CharacterConstants.c_Strength_Attr, PluginSettingsManager.c_Strength_Attr.Value),
    (CharacterConstants.c_Dexterity_Attr, PluginSettingsManager.c_Dexterity_Attr.Value),
    (CharacterConstants.c_Intelligence_Attr, PluginSettingsManager.c_Intelligence_Attr.Value),
    (CharacterConstants.c_Stamina_Attr, PluginSettingsManager.c_Stamina_Attr.Value),
    (CharacterConstants.c_StaminaRegen_Attr, PluginSettingsManager.c_StaminaRegen_Attr.Value),
    (CharacterConstants.c_Stun_Attr, PluginSettingsManager.c_Stun_Attr.Value),
    (CharacterConstants.c_StunRegen_Attr, PluginSettingsManager.c_StunRegen_Attr.Value),
    (CharacterConstants.c_ThreatScore_Attr, PluginSettingsManager.c_ThreatScore_Attr.Value),
    (CharacterConstants.c_HappinessRate_Attr, PluginSettingsManager.c_HappinessRate_Attr.Value),
    (CharacterConstants.c_Heat_Attr, PluginSettingsManager.c_Heat_Attr.Value),
    (CharacterConstants.c_Reborn_Attr, PluginSettingsManager.c_Reborn_Attr.Value),
    (CharacterConstants.c_HarvestDiscount_Attr, PluginSettingsManager.c_HarvestDiscount_Attr.Value),
    (CharacterConstants.c_CombatDiscount_Attr, PluginSettingsManager.c_CombatDiscount_Attr.Value),
    (CharacterConstants.c_Blessings_Attr, PluginSettingsManager.c_Blessings_Attr.Value),
    (CharacterConstants.c_SprintDiscount_Attr, PluginSettingsManager.c_SprintDiscount_Attr.Value),

    // Vital Attributes
    (CharacterConstants.c_Health_VAttr, PluginSettingsManager.c_Health_VAttr.Value),
    (CharacterConstants.c_Energy_VAttr, PluginSettingsManager.c_Energy_VAttr.Value),
    (CharacterConstants.c_Stun_VAttr, PluginSettingsManager.c_Stun_VAttr.Value),
    (CharacterConstants.c_Rest_VAttr, PluginSettingsManager.c_Rest_VAttr.Value),
    (CharacterConstants.c_Age_VAttr, PluginSettingsManager.c_Age_VAttr.Value),
    (CharacterConstants.c_RavenLeft_VAttr, PluginSettingsManager.c_RavenLeft_VAttr.Value),
    (CharacterConstants.c_Healing_VAttr, PluginSettingsManager.c_Healing_VAttr.Value),
    (CharacterConstants.c_Happiness_VAttr, PluginSettingsManager.c_Happiness_VAttr.Value),
    (CharacterConstants.c_Warmth_VAttr, PluginSettingsManager.c_Warmth_VAttr.Value),
    (CharacterConstants.c_Water_VAttr, PluginSettingsManager.c_Water_VAttr.Value),
    (CharacterConstants.c_Food_VAttr, PluginSettingsManager.c_Food_VAttr.Value),
    (CharacterConstants.c_PetFood_VAttr, PluginSettingsManager.c_PetFood_VAttr.Value),
    (CharacterConstants.c_Wetness_VAttr, PluginSettingsManager.c_Wetness_VAttr.Value),
    (CharacterConstants.c_Frost_VAttr, PluginSettingsManager.c_Frost_VAttr.Value),

    // Expertise
    (CharacterConstants.c_StoneExpertise_VAttr, PluginSettingsManager.c_StoneExpertise_VAttr.Value),
    (CharacterConstants.c_WoodExpertise_VAttr, PluginSettingsManager.c_WoodExpertise_VAttr.Value),
    (CharacterConstants.c_SkinningExpertise_VAttr, PluginSettingsManager.c_SkinningExpertise_VAttr.Value),
    (CharacterConstants.c_FishingExpertise_VAttr, PluginSettingsManager.c_FishingExpertise_VAttr.Value),
    (CharacterConstants.c_BuildingExpertise_VAttr, PluginSettingsManager.c_BuildingExpertise_VAttr.Value),
    (CharacterConstants.c_RangedCombatExpertise_VAttr, PluginSettingsManager.c_RangedCombatExpertise_VAttr.Value),
    (CharacterConstants.c_MeleeCombatExpertise_VAttr, PluginSettingsManager.c_MeleeCombatExpertise_VAttr.Value),
    (CharacterConstants.c_CraftingExpertise_VAttr, PluginSettingsManager.c_CraftingExpertise_VAttr.Value),
    (CharacterConstants.c_BlacksmithExpertise_VAttr, PluginSettingsManager.c_BlacksmithExpertise_VAttr.Value),
    (CharacterConstants.c_CarpentryExpertise_VAttr, PluginSettingsManager.c_CarpentryExpertise_VAttr.Value),
    (CharacterConstants.c_GatheringExpertise_VAttr, PluginSettingsManager.c_GatheringExpertise_VAttr.Value),
    (CharacterConstants.c_FirekeepingExpertise_VAttr, PluginSettingsManager.c_FirekeepingExpertise_VAttr.Value),
    (CharacterConstants.c_FarmingExpertise_VAttr, PluginSettingsManager.c_FarmingExpertise_VAttr.Value),
    (CharacterConstants.c_CookingExpertise_VAttr, PluginSettingsManager.c_CookingExpertise_VAttr.Value),
    (CharacterConstants.c_ShamanicExpertise_VAttr, PluginSettingsManager.c_ShamanicExpertise_VAttr.Value),

    // Experience Multipliers
    (CharacterConstants.c_WoodHarvestExpMultiplier_Attr, PluginSettingsManager.c_WoodHarvestExpMultiplier_Attr.Value),
    (CharacterConstants.c_StoneHarvestExpMultiplier_Attr, PluginSettingsManager.c_StoneHarvestExpMultiplier_Attr.Value),
    (CharacterConstants.c_CraftingExpMultiplier_Attr, PluginSettingsManager.c_CraftingExpMultiplier_Attr.Value),
    (CharacterConstants.c_GatheringExpMultiplier_Attr, PluginSettingsManager.c_GatheringExpMultiplier_Attr.Value),
    (CharacterConstants.c_BuildingExpMultiplier_Attr, PluginSettingsManager.c_BuildingExpMultiplier_Attr.Value),
    (CharacterConstants.c_FirekeepingExpMultiplier_Attr, PluginSettingsManager.c_FirekeepingExpMultiplier_Attr.Value),
    (CharacterConstants.c_HuntingExpMultiplier_Attr, PluginSettingsManager.c_HuntingExpMultiplier_Attr.Value),
    (CharacterConstants.c_SkinningExpMultiplier_Attr, PluginSettingsManager.c_SkinningExpMultiplier_Attr.Value),
    (CharacterConstants.c_FishingExpMultiplier_Attr, PluginSettingsManager.c_FishingExpMultiplier_Attr.Value),
    (CharacterConstants.c_BlacksmithExpMultiplier_Attr, PluginSettingsManager.c_BlacksmithExpMultiplier_Attr.Value),
    (CharacterConstants.c_CarpentryExpMultiplier_Attr, PluginSettingsManager.c_CarpentryExpMultiplier_Attr.Value),
    (CharacterConstants.c_FarmingExpMultiplier_Attr, PluginSettingsManager.c_FarmingExpMultiplier_Attr.Value),
    (CharacterConstants.c_MeleeCombatExpertiseMultiplier_Attr, PluginSettingsManager.c_MeleeCombatExpertiseMultiplier_Attr.Value),
    (CharacterConstants.c_RangedCombatExpertiseMultiplier_Attr, PluginSettingsManager.c_RangedCombatExpertiseMultiplier_Attr.Value),
    (CharacterConstants.c_CookingExpertiseMultiplier_Attr, PluginSettingsManager.c_CookingExpMultiplier_Attr.Value),
    (CharacterConstants.c_ShamanicExpertiseMultiplier_Attr, PluginSettingsManager.c_ShamanicExpertiseMultiplier_Attr.Value),

    // Proficiencies
    (CharacterConstants.c_WoodHarvestProf_Attr, PluginSettingsManager.c_WoodHarvestProf_Attr.Value),
    (CharacterConstants.c_StoneHarvestProf_Attr, PluginSettingsManager.c_StoneHarvestProf_Attr.Value),
    (CharacterConstants.c_CraftingProf_Attr, PluginSettingsManager.c_CraftingProf_Attr.Value),
    (CharacterConstants.c_GatheringProf_Attr, PluginSettingsManager.c_GatheringProf_Attr.Value),
    (CharacterConstants.c_BuildingProf_Attr, PluginSettingsManager.c_BuildingProf_Attr.Value),
    (CharacterConstants.c_FirekeepingProf_Attr, PluginSettingsManager.c_FirekeepingProf_Attr.Value),
    (CharacterConstants.c_HuntingProf_Attr, PluginSettingsManager.c_HuntingProf_Attr.Value),
    (CharacterConstants.c_SkinningProf_Attr, PluginSettingsManager.c_SkinningProf_Attr.Value),
        (CharacterConstants.c_FishingProf_Attr, PluginSettingsManager.c_FishingProf_Attr.Value),
    (CharacterConstants.c_BlacksmithProf_Attr, PluginSettingsManager.c_BlacksmithProf_Attr.Value),
    (CharacterConstants.c_CarpentryProf_Attr, PluginSettingsManager.c_CarpentryProf_Attr.Value),
    (CharacterConstants.c_FarmingProf_Attr, PluginSettingsManager.c_FarmingProf_Attr.Value),
    (CharacterConstants.c_MeleeCombatProf_Attr, PluginSettingsManager.c_MeleeCombatProf_Attr.Value),
    (CharacterConstants.c_RangedCombatProf_Attr, PluginSettingsManager.c_RangedCombatProf_Attr.Value),
    (CharacterConstants.c_CookingProf_Attr, PluginSettingsManager.c_CookingProf_Attr.Value),
    (CharacterConstants.c_ShamanicProf_Attr, PluginSettingsManager.c_ShamanicProf_Attr.Value),

    // Movement / Misc (only include those you want as part of the buff)
    (CharacterConstants.c_MovementMultiplier, PluginSettingsManager.c_MovementMultiplier.Value),
    (CharacterConstants.c_SprintSpeedMultiplier, PluginSettingsManager.c_SprintSpeedMultiplier.Value),
    (CharacterConstants.c_LastDamageTime, PluginSettingsManager.c_LastDamageTime.Value),
    (CharacterConstants.c_BellowsDrive, PluginSettingsManager.c_BellowsDrive.Value),
    (CharacterConstants.c_ForgeHeat_VAttr, PluginSettingsManager.c_ForgeHeat_VAttr.Value),
    (CharacterConstants.c_AirIntake_VAttr, PluginSettingsManager.c_AirIntake_VAttr.Value),
    (CharacterConstants.c_ProfficiencyMultiplier, PluginSettingsManager.c_ProfficiencyMultiplier.Value),
};

        // Apply them via helper
        AddAttributes(table, attributesToAdd);

        var effect = new StatusEffect
        {
            table = table,
            duration = PluginSettingsManager.CreativeBuffDuration.Value,
            persistent = false
        };

        Plugin.Log.LogInfo("[StatusEffectFactory] Successfully created Creative Mode effect.");
        return effect;
    }

    private static void AddAttributes(StatusEffectModifierTable table, IEnumerable<(int id, float value)> attributes)
    {
        foreach (var (id, value) in attributes)
        {
            // Skip sentinel values
            if (Math.Abs(value - (-1f)) < float.Epsilon)
            {
                //Plugin.Log.LogInfo($"[StatusEffectFactory] Skipped attribute {id} because value = -1f");
                continue;
            }

            var cfg = AttributeConfigHelpers.DiscoverAllAttributeConfigs()
                .FirstOrDefault(c => c.attributeId == id);

            if (cfg != null)
            {
                var elem = new StatusEffectModifierTable.AttributeElement
                {
                    targetAttribute = cfg,
                    modifier = new AttributeModifier(value, ModifierOperation.ADD)
                };
                table.attrElements.Add(elem);
                Plugin.Log.LogInfo($"[StatusEffectFactory] Added attrElement: {cfg.localizedName} = {elem.modifier.Value}");
            }
            else
            {
                Plugin.Log.LogWarning($"[StatusEffectFactory] AttributeConfig not found for ID {id}");
            }
        }
    }

    public static StatusEffect CreateStatusEffectClone(string effectName = "Effect_ShelteredCave")
    {
        Plugin.Log.LogInfo($"[StatusEffectFactory] Starting {effectName}Clone...");

        var allTables = DiscoverAllStatusEffectBlueprints();
        if (allTables == null || allTables.Count == 0)
        {
            Plugin.Log.LogWarning("[StatusEffectFactory] No status effect tables discovered.");
            return null;
        }
        Plugin.Log.LogInfo($"[StatusEffectFactory] Found {allTables.Count} tables.");

        var originalTable = allTables.FirstOrDefault(t => t != null && t.name != null && t.name.Contains(effectName));
        if (originalTable == null)
        {
            Plugin.Log.LogWarning($"[StatusEffectFactory] {effectName} not found. Check naming in discovered tables.");
            return null;
        }
        Plugin.Log.LogInfo($"[StatusEffectFactory] Found {effectName}- like table: {originalTable.name}");

        StatusEffectModifierTable clonedTable;
        try
        {
            clonedTable = ScriptableObject.CreateInstance<StatusEffectModifierTable>();
        }
        catch (Exception ex)
        {
            Plugin.Log.LogError($"[StatusEffectFactory] Failed to create cloned table: {ex}");
            return null;
        }

        // Copy metadata safely
        clonedTable.id = originalTable.id;
        clonedTable.localizedName = "Creative Mode";
        clonedTable.localizedDescription = "Creative Mode";
        clonedTable.maxStacks = 1;
        clonedTable.stackingBehavior = originalTable.stackingBehavior;
        clonedTable.effectType = originalTable.effectType;

        // Copy attributes and add a new one
        clonedTable.attrElements = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable.AttributeElement>();
        if (originalTable.attrElements != null)
        {
            // Example: add a new HappinessRate attribute element

            var happinessConfig = AttributeConfigHelpers.FindAttributeConfigById(CharacterConstants.c_HappinessRate_Attr);
            var staminaConfig = AttributeConfigHelpers.FindAttributeConfigByName("Stamina Regen");

            if (happinessConfig != null)
            {
                var newElem = new StatusEffectModifierTable.AttributeElement
                {
                    targetAttribute = happinessConfig,
                    modifier = new AttributeModifier(0.25f, ModifierOperation.ADD)
                };

                clonedTable.attrElements.Add(newElem);
                Plugin.Log.LogInfo($"[StatusEffectFactory] Added new attrElement: {happinessConfig.localizedName} = {newElem.modifier.Value}");
            }
        }

        var newEffect = new StatusEffect
        {
            table = originalTable,   // currently using the original table
        };

        Plugin.Log.LogInfo($"[StatusEffectFactory] Successfully cloned {effectName} effect.");
        return newEffect;
    }

    public static List<StatusEffectModifierTable> DiscoverAllStatusEffectBlueprints()
    {
        try
        {
            var bpType = Il2CppSystem.Type.GetType("SSSGame.StatusEffectModifierTable, Assembly-CSharp");
            if (bpType == null)
            {
                Plugin.Log.LogWarning("[StatusEffectFactory] Could not resolve StatusEffectModifierTable type.");
                return new List<StatusEffectModifierTable>();
            }

            var assets = Resources.FindObjectsOfTypeAll(bpType);
            if (assets == null || assets.Length == 0)
            {
                Plugin.Log.LogWarning("[StatusEffectFactory] No StatusEffectModifierTable assets found.");
                return new List<StatusEffectModifierTable>();
            }

            var list = assets.Select(a => a.TryCast<StatusEffectModifierTable>())
                             .Where(b => b != null)
                             .ToList();

            Plugin.Log.LogInfo($"[StatusEffectFactory] Found {list.Count} StatusEffectModifierTables.");
            return list;
        }
        catch (Exception ex)
        {
            Plugin.Log.LogInfo($"[StatusEffectFactory] DiscoverAllStatusEffectBlueprints failed: {ex.Message}");
            return new List<StatusEffectModifierTable>();
        }
    }

    /// <summary>
    /// Safely get the numeric value from an attribute element's modifier.
    /// </summary>
    public static float SafeGetModifierValue(dynamic attrElement)
    {
        if (attrElement == null) return 0f;

        try
        {
            var modifier = attrElement?.modifier;
            if (modifier == null) return 0f;

            var modType = modifier.GetType();
            var prop = modType.GetProperty("Value") ?? modType.GetProperty("value");
            if (prop != null)
            {
                object rawValue = prop.GetValue(modifier);
                if (rawValue is float f) return f;
                if (rawValue is double d) return (float)d;
                if (float.TryParse(rawValue?.ToString(), out var parsed)) return parsed;
            }

            var field = modType.GetField("Value") ?? modType.GetField("value");
            if (field != null)
            {
                object rawValue = field.GetValue(modifier);
                if (rawValue is float f2) return f2;
                if (rawValue is double d2) return (float)d2;
                if (float.TryParse(rawValue?.ToString(), out var parsed2)) return parsed2;
            }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"[StatusEffectFactory] SafeGetModifierValue failed: {ex.Message}");
        }

        return 0f;
    }

    /// <summary>
    /// Safely set the numeric value on an attribute element's modifier.
    /// </summary>
    public static void SetModifierValueSafely(dynamic attrElement, float newValue)
    {
        if (attrElement == null) return;

        var modifier = attrElement?.modifier;
        if (modifier == null) return;

        try
        {
            var modType = modifier.GetType();

            var prop = modType.GetProperty("Value") ?? modType.GetProperty("value");
            if (prop != null && prop.CanWrite)
            {
                prop.SetValue(modifier, Convert.ChangeType(newValue, prop.PropertyType));
                return;
            }

            var field = modType.GetField("Value") ?? modType.GetField("value");
            if (field != null)
            {
                field.SetValue(modifier, Convert.ChangeType(newValue, field.FieldType));
                return;
            }

            try { modifier.Value = newValue; } catch { }
        }
        catch (Exception ex)
        {
            Plugin.Log.LogWarning($"[StatusEffectFactory] SetModifierValueSafely failed: {ex.Message}");
        }
    }


}