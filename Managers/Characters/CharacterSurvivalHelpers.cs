using CreativeMode;
using eots.bepinex.mod.creative.Core;
using SSSGame;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public static class CharacterSurvivalHelper
    {
        // Resolve survival from a Character (defaults to Globals.Character)
        private static CharacterSurvival GetSurvival(Character character = null)
        {
            return (character ?? Globals.Character)?.GetComponent<CharacterSurvival>();
        }

        public static void ReportPlayerSurvival(Character character = null)
        {
            var survival = GetSurvival(character);
            if (survival == null)
            {
                Plugin.Log.LogInfo("No CharacterSurvival component found.");
                return;
            }

            string msg =
                $"Player Survival -> " +
                $"Food={survival.GetNormalizedFood()}, " +
                $"Water={survival.GetNormalizedWater()}, " +
                $"Warmth={survival.GetNormalizedWarmth()}, " +
                $"MaxFood={survival.GetMaxFood()}, " +
                $"IsFreezing={survival.IsFreezing}, " +
                $"IsStarving={survival.IsStarving}, " +
                $"IsDehydrated={survival.IsDehydrated}, " +
                $"IsSuffering={survival.IsSuffering}";

            Plugin.Log.LogInfo(msg);
        }

        // === Setters with safeguards ===

        public static void SetPlayerFood(Character character, float normalizedValue)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            float maxFood = survival.GetMaxFood();
            float target = Mathf.Clamp(normalizedValue * maxFood, 0f, maxFood);
            survival._foodVAttr?.SetValue(target);

            Plugin.Log.LogInfo($"Set player food to {target}/{maxFood}");
        }

        public static void SetPlayerWater(Character character, float value)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            // Clamp water between 0 and 100 (typical range)
            float target = Mathf.Clamp(value, 0f, 100f);
            survival._waterVAttr?.SetValue(target);

            Plugin.Log.LogInfo($"Set player water to {target}/100");
        }

        public static void SetPlayerWarmth(Character character, float value)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            // Clamp warmth between 0 and 100
            float target = Mathf.Clamp(value, 0f, 100f);
            survival._warmthVAttr?.SetValue(target);

            Plugin.Log.LogInfo($"Set player warmth to {target}/100");
        }

        public static void SetPlayerEnergy(Character character, float value)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            // Clamp energy between 0 and 200 (common stamina pool)
            float target = Mathf.Clamp(value, 0f, 200f);
            survival._energyVAttr?.SetValue(target);

            Plugin.Log.LogInfo($"Set player energy to {target}/200");
        }

        public static void SetPlayerHealth(Character character, float value)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            // Use Character.MaxHealth for safeguard
            float maxHealth = (character ?? Globals.Character)?.MaxHealth ?? 200f;
            float target = Mathf.Clamp(value, 0f, maxHealth);
            survival._healthVAttr?.SetValue(target);

            Plugin.Log.LogInfo($"Set player health to {target}/{maxHealth}");
        }

        // === Increase all stats by X (with safeguards) ===
        public static void IncreaseAll(Character character, float amount)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            float maxFood = survival.GetMaxFood();
            survival._foodVAttr?.SetValue(Mathf.Clamp((survival._foodVAttr?.GetValue() ?? 0f) + amount, 0f, maxFood));

            survival._waterVAttr?.SetValue(Mathf.Clamp((survival._waterVAttr?.GetValue() ?? 0f) + amount, 0f, 100f));
            survival._warmthVAttr?.SetValue(Mathf.Clamp((survival._warmthVAttr?.GetValue() ?? 0f) + amount, 0f, 100f));
            //survival._energyVAttr?.SetValue(Mathf.Clamp((survival._energyVAttr?.GetValue() ?? 0f) + amount, 0f, 200f));

            float maxHealth = (character ?? Globals.Character)?.MaxHealth ?? 200f;
            survival._healthVAttr?.SetValue(Mathf.Clamp((survival._healthVAttr?.GetValue() ?? 0f) + amount, 0f, maxHealth));

            //Plugin.Log.LogInfo($"Increased all survival stats by {amount}.");
        }

        // Convenience: refill everything to max
        public static void RefillAll(Character character = null)
        {
            var survival = GetSurvival(character);
            if (survival == null) return;

            SetPlayerFood(character, 1f);   // normalized
            SetPlayerWater(character, 100f);
            SetPlayerWarmth(character, 100f);
            //SetPlayerEnergy(character, 200f); //energy regens, but leaving it for reference
            SetPlayerHealth(character, (character ?? Globals.Character)?.MaxHealth ?? 200f);

            Plugin.Log.LogInfo($"Refilled all survival stats to full for {character.name}");
        }
    }
}
