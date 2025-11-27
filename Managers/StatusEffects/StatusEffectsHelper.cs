using CreativeMode;
using eots.bepinex.mod.Core;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using SandSailorStudio.Attributes;
using SSSGame;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using static eots.bepinex.mod.creative.Core.Constants;
using static SSSGame.StatusEffectModifierTable;

namespace eots.bepinex.mod.Managers.StatusEffects
{
    public static class StatusEffectsHelper
    {
        private static readonly Dictionary<string, float> _originalValues = new();
        public static StatusEffect CreativeStatusEffect;

        // Convenience: dump the last intercepted effect
        public static void DumpCreativeStatusEffect()
        {
            Plugin.Log.LogInfo("####### [DumpCreativeStatusEffect ] ##########");
            DescribeEffect(CreativeStatusEffect);
            Plugin.Log.LogInfo("##############################################");
        }

        public static void ApplyCreativeStatusEffect(Character character, float duration = 10f)
        {
          
            if (CreativeStatusEffect?.table == null)
            {
                Plugin.Log.LogError("[ApplyCreativeStatusEffect] CreativeStatusEffect or its table is null.");
                return;
            }

            var manager = character?.GetStatusEffectManager();
            if (manager == null)
            {
                Plugin.Log.LogWarning("[StatusEffectApplyPostfix] Manager was null, skipping apply.");
                return;
            }
            CreativeStatusEffect.duration = duration;

            manager.Apply(CreativeStatusEffect);
            Plugin.Log.LogInfo($"Applied test effect: {CreativeStatusEffect.table.name}");
        }

        public static void DescribeEffect(StatusEffect effect)
        {
            if (effect == null)
                effect = StatusEffectsHelper.CreativeStatusEffect;

            var sb = new StringBuilder();

            sb.AppendLine("=== StatusEffect Dump ===");
            sb.AppendLine($"Duration: {effect?.duration}");
            sb.AppendLine($"Persistent: {effect?.persistent}");

            if (effect?.table != null)
            {
                var t = effect.table;
                sb.AppendLine("--- Table Info ---");
                sb.AppendLine($"ID: {t.id}");
                sb.AppendLine($"Name: {t.localizedName}");
                sb.AppendLine($"Description: {t.localizedDescription}");
                sb.AppendLine($"EffectType: {t.effectType}");
                sb.AppendLine($"MaxStacks: {t.maxStacks}");
                sb.AppendLine($"StackingBehaviour: {t.stackingBehavior}");
                sb.AppendLine($"Icon: {t.icon}");
                sb.AppendLine($"MessageAdded: {t.messageTextAdded}");
                sb.AppendLine($"MessageRemoved: {t.messageTextRemoved}");

                // Attributes
                if (t.attrElements != null)
                {
                    sb.AppendLine("--- Attribute Elements ---");
                    foreach (var attr in t.attrElements)
                    {
                        var cfg = attr.targetAttribute as AttributeConfig;
                        var mod = attr.modifier as AttributeModifier;

                        string attrName = cfg != null ? cfg.localizedName : "(null)";
                        int attrId = cfg != null ? cfg.attributeId : -1;
                        float value = mod != null ? mod.Value : 0f;
                        var op = mod != null ? mod.Operation : ModifierOperation.ADD;

                        sb.AppendLine($"Target: {attrName} (ID {attrId}), Modifier: {value} ({op})");
                    }
                }
            }

            Plugin.Log.LogInfo(sb.ToString());
        }




        public static void CacheOriginalValues()
        {
            var blueprints = DiscoverAllStatusEffectBlueprints();
            if (blueprints == null || blueprints.Count == 0)
            {
                Plugin.Log.LogWarning("[StatusEffectsHelper] No status effect blueprints found during cache.");
                return;
            }

            foreach (var se in blueprints)
            {
                if (se?.attrElements == null) continue;

                foreach (var item in se.attrElements)
                {
                    var attrName = item?.targetAttribute?.name;
                    if (string.IsNullOrEmpty(attrName)) continue;

                    float currentValue = SafeGetModifierValue(item);
                    if (!_originalValues.ContainsKey(attrName))
                    {
                        _originalValues[attrName] = currentValue;
                        Plugin.Log.LogInfo($"[StatusEffectsHelper] Cached {attrName} = {currentValue}");
                    }
                }
            }
        }

        public static void ApplyAttributeValue(Creative_TargetAttributeType attribute, float value)
        {
            var blueprints = DiscoverAllStatusEffectBlueprints();
            if (blueprints == null || blueprints.Count == 0)
            {
                Plugin.Log.LogWarning("[StatusEffectsHelper] No status effect blueprints found when applying attribute update.");
                return;
            }

            string attributeName = attribute.ToString();

            foreach (var se in blueprints)
            {
                if (se?.attrElements == null) continue;

                foreach (var item in se.attrElements)
                {
                    if (item?.targetAttribute?.name == attributeName)
                    {
                        SetModifierValueSafely(item, value);
                        //Plugin.Log.LogInfo($"[StatusEffectsHelper] Set {attributeName} to {value}");
                    }
                }
            }
        }

        public static void AddOrUpdateAttribute(Creative_StatusEffectType effect, Creative_TargetAttributeType attribute, float value)
        {
            var blueprints = DiscoverAllStatusEffectBlueprints();
            if (blueprints == null || blueprints.Count == 0)
            {
                Plugin.Log.LogWarning("[StatusEffectsHelper] No status effect blueprints found when adding/updating attribute.");
                return;
            }

            string effectName = effect.ToString();
            StatusEffectModifierTable bp = null;

            // Find the blueprint by name
            foreach (var b in blueprints)
            {
                if (b != null && b.name == effectName)
                {
                    bp = b;
                    break;
                }
            }

            if (bp == null)
            {
                Plugin.Log.LogWarning($"[StatusEffectsHelper] Status effect {effectName} not found.");
                return;
            }

            string attributeName = attribute.ToString();
            StatusEffectModifierTable.AttributeElement existing = null;

            // Look for existing attribute element
            if (bp.attrElements != null)
            {
                foreach (var el in bp.attrElements)
                {
                    if (el?.targetAttribute != null && el.targetAttribute.GetName() == attributeName)
                    {
                        existing = el;
                        break;
                    }
                }
            }

            if (existing != null)
            {
                SetModifierValueSafely(existing, value);
                //Plugin.Log.LogInfo($"[StatusEffectsHelper] Updated {attributeName} to {value} in {effectName}");
            }
            else
            {
                // Load AttributeConfig from Resources
                var attrConfig = LoadAttributeConfig(attributeName);
                if (attrConfig == null)
                {
                    Plugin.Log.LogWarning($"[StatusEffectsHelper] AttributeConfig for {attributeName} not found.");
                    return;
                }

                var newElement = new StatusEffectModifierTable.AttributeElement
                {
                    targetAttribute = attrConfig
                };
                SetModifierValueSafely(newElement, value);

                bp.attrElements.Add(newElement);
                Plugin.Log.LogInfo($"[StatusEffectsHelper] Added {attributeName}={value} to {effectName}");
            }
        }

        private static AttributeConfig LoadAttributeConfig(string attributeName)
        {
            // Assuming all AttributeConfigs are stored in Resources/Attributes
            var configs = Resources.LoadAll<AttributeConfig>("Attributes");
            return configs.FirstOrDefault(c => c.GetName() == attributeName);
        }

        public static void ZeroOutNegativeAttributes()
        {
            try
            {
                var blueprints = DiscoverAllStatusEffectBlueprints();
                if (blueprints == null || blueprints.Count == 0)
                {
                    Plugin.Log.LogWarning("[StatusEffectsHelper] No status effect blueprints found when zeroing out negatives.");
                    return;
                }

                foreach (var bp in blueprints)
                {
                    if (bp?.attrElements == null) continue;

                    foreach (var el in bp.attrElements)
                    {
                        if (el?.targetAttribute == null) continue;

                        float currentValue = SafeGetModifierValue(el);
                        if (currentValue < 0)
                        {
                            SetModifierValueSafely(el, 0f);

                            //Plugin.Log.LogInfo($"[StatusEffectsHelper] Zeroed out {el.targetAttribute.name} (was {currentValue}) in {bp.name}");
                        }
                    }
                }

                Plugin.Log.LogInfo("[StatusEffectsHelper] Finished zeroing out negative attributes.");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"[StatusEffectsHelper] ZeroOutNegativeAttributes failed: {ex.Message}");
            }
        }


        public static void LogActiveStatusEffects(Character character)
        {
            if (character == null)
            {
                Plugin.Log.LogWarning("[StatusEffectsHelper] Character is null.");
                return;
            }

            var statusEffectManager = character.GetComponent<StatusEffectManager>();
            if (statusEffectManager == null)
            {
                Plugin.Log.LogWarning("[StatusEffectsHelper] No StatusEffectManager found on character.");
                return;
            }

            // Discover all blueprints once
            var blueprints = DiscoverAllStatusEffectBlueprints();
            if (blueprints == null || blueprints.Count == 0)
            {
                Plugin.Log.LogWarning("[StatusEffectsHelper] No status effect blueprints found.");
                return;
            }

            Plugin.Log.LogInfo($"=== Active Status Effects for {character.name} ===");

            foreach (var effect in blueprints)
            {
                if (effect == null) continue;

                if (statusEffectManager.HasStatusEffect(effect))
                {
                    string displayName = SafeGetDisplayName(effect);
                    Plugin.Log.LogInfo($"Active: {effect.name} ({displayName})");

                    // Optionally dump attributes too
                    if (effect.attrElements != null)
                    {
                        foreach (var el in effect.attrElements)
                        {
                            if (el?.targetAttribute != null)
                            {
                                float value = SafeGetModifierValue(el);
                                Plugin.Log.LogInfo($"   - {el.targetAttribute.GetName()} = {value}");
                            }
                        }
                    }
                }
            }

            Plugin.Log.LogInfo("=======================================");
        }

        // -------------------------
        // Internal helpers
        // -------------------------

        public static List<StatusEffectModifierTable> DiscoverAllStatusEffectBlueprints()
        {
            try
            {
                var bpType = Il2CppSystem.Type.GetType("SSSGame.StatusEffectModifierTable, Assembly-CSharp");
                if (bpType == null)
                {
                    Plugin.Log.LogWarning("[StatusEffectsHelper] Could not resolve StatusEffectModifierTable type.");
                    return new List<StatusEffectModifierTable>();
                }

                var assets = Resources.FindObjectsOfTypeAll(bpType);
                if (assets == null || assets.Length == 0)
                {
                    Plugin.Log.LogWarning("[StatusEffectsHelper] No StatusEffectModifierTable assets found.");
                    return new List<StatusEffectModifierTable>();
                }

                var list = assets.Select(a => a.TryCast<StatusEffectModifierTable>())
                                 .Where(b => b != null)
                                 .ToList();

                return list;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogInfo($"[StatusEffectsHelper] DiscoverAllStatusEffectBlueprints failed: {ex.Message}");
                return new List<StatusEffectModifierTable>();
            }
        }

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
                Plugin.Log.LogWarning($"[StatusEffectsHelper] SafeGetModifierValue failed: {ex.Message}");
            }

            return 0f;
        }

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
                Plugin.Log.LogWarning($"[StatusEffectsHelper] SetModifierValueSafely failed: {ex.Message}");
            }
        }

        public static void ExportAllStatusEffectsToXml()
        {
            try
            {
                var blueprints = DiscoverAllStatusEffectBlueprints();
                if (blueprints == null || blueprints.Count == 0)
                {
                    Plugin.Log.LogWarning("[StatusEffectsHelper] No status effect blueprints found for export.");
                    return;
                }

                var root = new System.Xml.Linq.XElement("StatusEffectExport");

                foreach (var bp in blueprints)
                {
                    var bpElement = new System.Xml.Linq.XElement("StatusEffect",
                        new System.Xml.Linq.XAttribute("Name", bp.name ?? string.Empty),
                        new System.Xml.Linq.XAttribute("DisplayName", SafeGetDisplayName(bp)));

                    if (bp.attrElements != null)
                    {
                        var attrsEl = new System.Xml.Linq.XElement("AttributeElements");
                        foreach (var el in bp.attrElements)
                        {
                            string targetName = el?.targetAttribute?.name ?? "null";
                            float modifierValue = SafeGetModifierValue(el);

                            var attrEl = new System.Xml.Linq.XElement("AttributeElement",
                                new System.Xml.Linq.XAttribute("TargetAttribute", targetName),
                                new System.Xml.Linq.XAttribute("ModifierValue", modifierValue.ToString()));

                            attrsEl.Add(attrEl);
                        }
                        bpElement.Add(attrsEl);
                    }

                    root.Add(bpElement);
                }

                string filePath = System.IO.Path.Combine(Globals.XMLExportDirectory, "StatusEffectsExport.xml");
                root.Save(filePath);

                Plugin.Log.LogInfo($"[StatusEffectsHelper] Export complete. File saved to: {filePath}");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogInfo($"[StatusEffectsHelper] Export failed: {ex.Message}");
            }
        }

        public static string SafeGetDisplayName(StatusEffectModifierTable bp)
        {
            if (bp == null) return string.Empty;

            try
            {
                var t = bp.GetType();

                var field = t.GetField("displayName", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    var v = field.GetValue(bp) as string;
                    if (!string.IsNullOrEmpty(v)) return v;
                }

                var prop = t.GetProperty("DisplayName", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (prop != null)
                {
                    var v = prop.GetValue(bp) as string;
                    if (!string.IsNullOrEmpty(v)) return v;
                }
            }
            catch (Exception ex)
            {
                Plugin.Log.LogWarning($"[StatusEffectsHelper] SafeGetDisplayName failed: {ex.Message}");
            }

            return bp.name ?? string.Empty;
        }
    }
}