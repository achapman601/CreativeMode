using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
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
        Plugin.Log.LogInfo("[StatusEffectFactory] Creating Creative Mode effect...");

        // Create a brand new table
        var table = ScriptableObject.CreateInstance<StatusEffectModifierTable>();
        // Load all sprites once(e.g.at startup)
        SpriteHelpers.LoadAllSprites();

        // Fetch a sprite by name
        //UIFlat_Icon_flower"
        string iconName = "UIFlat_icon_house2";
        var newIcon = SpriteHelpers.FetchSprite(iconName);

        table.id = SSSGame.CharacterConstants.c_HousingPoints_Attr; // using HousingPoints attribute ID as a unique identifier
        table.maxStacks = 23;
        table.stackingBehavior = StatusEffectModifierTable.StackingBehaviour.Independent;
        table.icon = newIcon;
        table.iconColor = Color.green;
        table.textColor = Color.white;

        table.localizedName = "Creative Mode"; // prevent localization lookup
        table.name = "Creative Mode";
        table.localizedDescription = "In Creative Mode, you are free from all restrictions.";
        table.messageTextAdded = "Creative Mode applied!";
        table.messageTextRemoved = "Creative Mode removed!";

        table.effectType = StatusEffectTypeCache.Get(StatusEffectTypeEnum.Buff);

        // Initialize required lists
        table.attrElements = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable.AttributeElement>();
        table.vattrElements = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable.VariableAttributeElement>();
        table.CureList = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable>();

        // Example: list of attribute IDs and modifiers you want to add
        var attributesToAdd = new List<(int id, float value)>
                {
                    (CharacterConstants.c_Strength_Attr, 200f),
                    (CharacterConstants.c_HappinessRate_Attr, 2.0f),
                    (CharacterConstants.c_Hunger_Attr, 0f),
                    (CharacterConstants.c_Thirst_Attr, 0f),
                    (CharacterConstants.c_Sleep_Attr, 5f),
                 };

        foreach (var (id, value) in attributesToAdd)
        {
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


        var effect = new StatusEffect
        {
            table = table,
            duration = 100000f,
            persistent = false
        };

        Plugin.Log.LogInfo("[StatusEffectFactory] Successfully created Creative Mode effect.");
        return effect;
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