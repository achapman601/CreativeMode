using System.Collections;
using BepInEx.Unity.IL2CPP.Utils;
using UnityEngine;

namespace eots.bepinex.mod.creative.Core
{
    public class CoroutineHelper : MonoBehaviour
    {
        private void Start()
        {
            DontDestroyOnLoad(this);
        }

        internal Coroutine StartCoroutineHelper(IEnumerator coroutine)
        {
            return this.StartCoroutine(coroutine);
        }

        internal void StopCoroutineHelper(Coroutine coroutine)
        {
            StopCoroutine(coroutine);
        }
    }
}
