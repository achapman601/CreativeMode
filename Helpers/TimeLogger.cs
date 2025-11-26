using CreativeMode;
using PlayFab.ClientModels;
using SandSailorStudio.TerrainGeneration;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Characters
{
    public class TimeLogger : MonoBehaviour
    {
        private float elapsed = 0f;
        private float logInterval = 2f;

        void Start()
        {
            Plugin.Log.LogInfo("TimeLogger Started");
        }


        void Update()
        {
            // accumulate time using deltaTime
            elapsed += Time.deltaTime;

            if (elapsed >= logInterval)
            {
                elapsed = 0f; // reset counter
                Plugin.Log.LogInfo($"[TimeLogger] Current game time: {Time.time:F2} seconds since start");
            }
        }
    }
}