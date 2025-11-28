using CreativeMode;
using eots.bepinex.mod.creative.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace eots.bepinex.mod.creative.Managers
{
    public class SceneWatcherManager : MonoBehaviour
    {
        private Action<Scene, Scene> _sceneChangedHandler;

        private void OnEnable()
        {
            _sceneChangedHandler = HandleSceneChanged;
            SceneManager.activeSceneChanged += _sceneChangedHandler;
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= _sceneChangedHandler;
        }

        private void HandleSceneChanged(Scene oldScene, Scene newScene)
        {
            Plugin.Log.LogInfo($"[SceneWatcher] Scene changed from '{oldScene.name}' to '{newScene.name}'");
            Globals.CharacterPatchWasInitialized = false;
        }
    }
}
