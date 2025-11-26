using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Core
{
    public static class GameObjectFactory
    {
        public static T CreatePersistentHelper<T>() where T : MonoBehaviour
        {
            var existing = UnityEngine.Object.FindObjectOfType<T>();
            if (existing != null) return existing;

            var go = new GameObject(typeof(T).Name); // 🔥 Use type name as GameObject name
            var component = go.AddComponent<T>();

            SetActiveRecursively(go, true);
            component.enabled = true;

            UnityEngine.Object.DontDestroyOnLoad(go);
            //Plugin.Log.LogInfo($"[GameObjectFactory] Created persistent helper: {typeof(T).Name}");
            //TODO - Error
            //[Info   :   Console] [GameObjectFactory] Created persistent helper: CoroutineHelper
            //[Error  :     Unity] / Client / LoginWithSteam: EvaluationModePlayerCountExceeded
            //[Warning: Unity] DontDestroyOnLoad only works for root GameObjects or components on root GameObjects.
            return component;
        }


        public static Transform CreateChildTransform(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null) return child;

            var newChild = new GameObject(name).transform;
            newChild.SetParent(parent);
            newChild.localPosition = Vector3.zero;

            //Plugin.Log.LogInfo($"[GameObjectFactory] Created child transform: {name} for parent: {parent.name}");
            return newChild;
        }

        public static void SetActiveRecursively(GameObject go, bool active)
        {
            go.SetActive(active);

            var transform = go.transform;
            for (int i = 0; i < transform.childCount; i++)
            {
                var child = transform.GetChild(i);
                SetActiveRecursively(child.gameObject, active);
            }
        }
    }
}
