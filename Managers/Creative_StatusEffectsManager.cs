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
            OverrideExistingStatusEffects();
        }

        private void Update()
        {

        }

        private void OverrideExistingStatusEffects()
        {
            StatusEffectsHelper.ApplyAttributeValue(Constants.Creative_TargetAttributeType.Attribute_SprintSpeedMultiplier, 1.2f);
            StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Strength, 30);

            //StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Stamina, 0);
            //StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_StaminaRegen, 0);
            //StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Vitality, 0);
            //StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_HappinessRate, 0);
            //StatusEffectsHelper.ApplyAttributeValue(Creative_TargetAttributeType.Attribute_Temperature, 0);
        }

    }
}


