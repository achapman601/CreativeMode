using CreativeMode;
using eots.bepinex.mod.creative.Core;
using eots.bepinex.mod.creative.Helpers;
using eots.bepinex.mod.creative.Managers.Characters;
using eots.bepinex.mod.Managers.StatusEffects;
using Il2CppSystem.Linq.Expressions.Interpreter;
using Invector.vCharacterController;
using SSSGame;
using SSSGame.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers.Inputs
{
    internal static class InputHelpers
    {
        private static List<GameObject> objects;

        public static void FKeyInputs()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                SpawnerSpatialFilter.BuildClusteredSpawnerQueue(10f);
            }


            if (Input.GetKeyDown(KeyCode.F6))
            {
                SpawnerSpatialFilter.RevealNextSpawner(radiusStep: 50f, orbitTime: 5f, addMarker: true);
            }

            if (Input.GetKeyDown(KeyCode.F7))
            {
                SpawnerSpatialFilter.ScanLocationInBatches(
                 location: Globals.Character.transform.position,
                 totalRings: 5,
                 batchSize: 5,
                 radiusStep: 100f,
                 orbitTime: 2f,
                 addMarker: true);
            }


            if (Input.GetKeyDown(KeyCode.F8))
            {

                SpawnerSpatialFilter.ScanLocationInBatches(
                    location: Vector3.zero,
                    totalRings: 60,
                    batchSize: 10,
                    radiusStep: 160f,
                    orbitTime: 10f,
                    addMarker: true);
            }

            if (Input.GetKeyDown(KeyCode.F9))
            {
                //SpawnerSpatialFilter.LogMasterSpawnerList();
                SpawnerScanner.Scan();
            }


            if (Input.GetKeyDown(KeyCode.F10))
            {
                
                SpawnerScanner.LogAllSpawners();
                //ObjectSearcher.FindSubcomponentSpawners();
                //StructureHelpers.GetClosestGameObjects(Globals.Character.transform, 30f, 10, 6);
            }

            if (Input.GetKeyDown(KeyCode.F11))
            {
                SpawnerScanner.LogUniqueSpawnerNames();
            }

            //if (Input.GetKeyDown(KeyCode.F8))
            //{
            //    //Plugin.Log.LogInfo("GetKeyDown[KeyCode.F8]");
            //    //StatusEffectsHelper.ApplyCreativeStatusEffect(Globals.Character, 1200f);

                //}

                //if (Input.GetKeyDown(KeyCode.F9))
                //{
                //    // Spawns 10 fairies, 10 units apart, orbiting in 30s, no waypoints
                //    //GameMapHelpers.LaunchAFairyRingSet(Globals.Character.transform, rings: 18, radiusStep: 40f, orbitTime: 230f);
                //}

                //if (Input.GetKeyDown(KeyCode.F10))
                //    CharacterSurvivalHelper.RefillAll();
        }



    }
}
