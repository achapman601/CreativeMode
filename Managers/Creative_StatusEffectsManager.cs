using eots.bepinex.mod.Core;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.Managers.StatusEffects;
using System.Collections;
using UnityEngine;
using static eots.bepinex.mod.creative.Core.Constants;


namespace eots.bepinex.mod.creative.Managers
{
    internal class Creative_StatusEffectsManager : MonoBehaviour
    {


        private void Start()
        {
            ZeroOutNegativeStatusEffects();
            ApplyStatusEffects();
        }

        private void Update()
        {

        }

        private void ApplyStatusEffects()
        {
            StatusEffectsHelper.ApplyAttributeValue(Constants.Creative_TargetAttributeType.Attribute_SprintSpeedMultiplier, 1.2f);
        }

        private void ZeroOutNegativeStatusEffects()
        {
            // Reset negative stamina values
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Stamina, 0);

            // Reset negative stamina regen values
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_StaminaRegen, 0);

            // Reset negative vitality values
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Vitality, 0);

            // Reset negative strength values
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Strength, 0);

            // Reset negative happiness rate values
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_HappinessRate, 0);

            // Reset negative temperature values
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Temperature, 0);
        }
    }
}


