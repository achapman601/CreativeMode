using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.Managers.StatusEffects;
using SandSailorStudio.Attributes;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class StatusEffectFactory
{
    /// <summary>
    /// Discover all StatusEffectModifierTable blueprints in the game.
    /// </summary>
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
            return list;
        }
        catch (Exception ex)
        {
            Plugin.Log.LogInfo($"[StatusEffectFactory] DiscoverAllStatusEffectBlueprints failed: {ex.Message}");
            return new List<StatusEffectModifierTable>();
        }
    }

    public static AttributeConfig FindAttributeConfigById(int id)
    {
        var allConfigs = DiscoverAllAttributeConfigs();
        return allConfigs.FirstOrDefault(cfg => cfg.attributeId == id);
    }

    public static List<AttributeConfig> DiscoverAllAttributeConfigs()
    {
        try
        {
            var attrType = Il2CppSystem.Type.GetType("SandSailorStudio.Attributes.AttributeConfig, SandSailorStudio");
            if (attrType == null)
            {
                Plugin.Log.LogWarning("[StatusEffectFactory] Could not resolve AttributeConfig type.");
                return new List<AttributeConfig>();
            }

            var assets = Resources.FindObjectsOfTypeAll(attrType);
            if (assets == null || assets.Length == 0)
            {
                Plugin.Log.LogWarning("[StatusEffectFactory] No AttributeConfig assets found.");
                return new List<AttributeConfig>();
            }

            var list = assets.Select(a => a.TryCast<AttributeConfig>())
                             .Where(b => b != null)
                             .ToList();

            //Plugin.Log.LogInfo($"[StatusEffectFactory] Found {list.Count} AttributeConfigs.");
            //foreach (var cfg in list) 
            //{
            //    Plugin.Log.LogInfo($"{cfg.attributeId} / {cfg.name}");
            //}

            return list;
        }
        catch (Exception ex)
        {
            Plugin.Log.LogInfo($"[StatusEffectFactory] DiscoverAllAttributeConfigs failed: {ex.Message}");
            return new List<AttributeConfig>();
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

    public static StatusEffect CreateStatusEffectClone(string effectName = "Effect_StoneJotunTotemBuff")
    {
        Plugin.Log.LogInfo("[StatusEffectFactory] Starting Create{effectName}Clone...");

        var allTables = DiscoverAllStatusEffectBlueprints();
        if (allTables == null || allTables.Count == 0)
        {
            Plugin.Log.LogWarning("[StatusEffectFactory] No status effect tables discovered.");
            return null;
        }
        Plugin.Log.LogInfo($"[StatusEffectFactory] Found {allTables.Count} tables.");

        // Debug: list all names
        //foreach (var t in allTables.Take(20))
        //{
        //    var name = StatusEffectsHelper.SafeGetDisplayName(t);
        //    Plugin.Log.LogInfo($"[StatusEffectFactory] Table: {name} / {t.name} / {t.localizedName}");
        //}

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

        clonedTable.id = 9001;
        clonedTable.localizedName = "Creative Mode";
        clonedTable.localizedDescription = "Creative Mode";
        clonedTable.maxStacks = 1;
        clonedTable.stackingBehavior = originalTable.stackingBehavior;
        clonedTable.effectType = originalTable.effectType;

        // Copy attributes
        clonedTable.attrElements = new Il2CppSystem.Collections.Generic.List<StatusEffectModifierTable.AttributeElement>();
        if (originalTable.attrElements != null)
        {
            // Look up the existing HappinessRate attribute config
            var happinessConfig = FindAttributeConfigById(CharacterConstants.c_HappinessRate_Attr);
            if (happinessConfig == null)
            {
                Plugin.Log.LogWarning("[StatusEffectFactory] Could not find HappinessRate AttributeConfig.");
            }
            else
            {
                // Create a fresh modifier
                var newModifier = new AttributeModifier(0.25f, ModifierOperation.ADD);

                // Create a new element tied to the existing config
                var newElem = new StatusEffectModifierTable.AttributeElement
                {
                    targetAttribute = happinessConfig,
                    modifier = newModifier
                };

                clonedTable.attrElements.Add(newElem);

                Plugin.Log.LogInfo($"[StatusEffectFactory] Added new attrElement: {happinessConfig.localizedName} = {newModifier.Value}");
            }
        }

        var newEffect = new StatusEffect
        {
            table = clonedTable,
            duration = 10f,
            persistent = false
        };

        Plugin.Log.LogInfo("[StatusEffectFactory] Successfully cloned rest effect.");
        return newEffect;
    }
}