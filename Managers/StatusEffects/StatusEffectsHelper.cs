using CreativeMode;
using eots.bepinex.mod.Core;
using eots.bepinex.mod.creative.Core;
using SandSailorStudio.Attributes;
using SSSGame;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace eots.bepinex.mod.Managers.StatusEffects
{
    public static class StatusEffectsHelper
    {
        public static StatusEffect CreativeStatusEffect;

        // Dump the current creative effect
        public static void DumpCreativeStatusEffect()
        {
            Plugin.Log.LogInfo("####### [DumpCreativeStatusEffect ] ##########");
            DescribeEffect(CreativeStatusEffect);
            Plugin.Log.LogInfo("##############################################");
        }

        // Apply the creative effect to a character
        public static void ApplyCreativeStatusEffect(Character character, float duration = 10f)
        {
            if (StatusEffectsHelper.CreativeStatusEffect == null)
                StatusEffectsHelper.CreativeStatusEffect = StatusEffectFactory.CreateCreativeModeEffect();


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

        // Describe an effect in detail
        public static void DescribeEffect(StatusEffect effect)
        {
            if (effect == null)
                effect = CreativeStatusEffect;

            var sb = new StringBuilder();
            sb.AppendLine("=== StatusEffect Dump ===");
            sb.AppendLine($"Duration: {effect?.duration}");
            sb.AppendLine($"Persistent: {effect?.persistent}");

            if (effect?.table != null)
            {
                var t = effect.table;
                sb.AppendLine("--- Table Info ---");
                sb.AppendLine($"ID: {t.id}");
                sb.AppendLine($"Name: {t.name}");
                sb.AppendLine($"Description: {t.localizedDescription}");
                sb.AppendLine($"EffectType: {t.effectType?.name}");
                sb.AppendLine($"MaxStacks: {t.maxStacks}");
                sb.AppendLine($"StackingBehaviour: {t.stackingBehavior}");
                sb.AppendLine($"Icon: {t.icon}");
                sb.AppendLine($"MessageAdded: {t.messageTextAdded}");
                sb.AppendLine($"MessageRemoved: {t.messageTextRemoved}");

                if (t.attrElements != null && t.attrElements.Count > 0)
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

        // Discover all status effect blueprints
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

                return assets.Select(a => a.TryCast<StatusEffectModifierTable>())
                             .Where(b => b != null)
                             .ToList();
            }
            catch (System.Exception ex)
            {
                Plugin.Log.LogInfo($"[StatusEffectsHelper] DiscoverAllStatusEffectBlueprints failed: {ex.Message}");
                return new List<StatusEffectModifierTable>();
            }
        }

        public static string SafeGetDisplayName(StatusEffectModifierTable bp)
        {
            if (bp == null) return string.Empty;

            // Prefer localizedName if set
            if (!string.IsNullOrEmpty(bp.localizedName))
                return bp.localizedName;

            // Fall back to Unity object name
            if (!string.IsNullOrEmpty(bp.name))
                return bp.name;

            return "(Unnamed StatusEffect)";
        }
    }
}