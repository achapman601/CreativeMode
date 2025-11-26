using CreativeMode;
using eots.bepinex.mod.creative.Managers.Characters;
using SSSGame.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Helpers
{
    public class GameMapHelpers
    {
        public static void LaunchAFairy(Transform transform = null)
        {
            if (transform == null)
            {
                Plugin.Log.LogInfo("[GameMapHelpers] LaunchAFairy called with null transform; no action taken.");
                return;
            }
            GameObject fairyObj = new GameObject("MapRevealFairy");
            var fairy = fairyObj.AddComponent<MapRevealFairy>();
            fairyObj.transform.position = transform != null ? transform.position : new Vector3(0f, 0f, 0f);
            var mapManager = GameObject.FindObjectOfType<UIGameMapManager>();
            if (mapManager != null)
            {
                mapManager.RegisterExplorer(fairyObj.transform);
                Plugin.Log.LogInfo("[CharacterPatch] Explorer registered: MapRevealFairy at origin");
            }   
        }
    }
}
