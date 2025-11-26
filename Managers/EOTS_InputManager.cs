using eots.bepinex.mod.creative.Managers.Inputs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.creative.Managers
{
    internal class EOTS_InputManager : MonoBehaviour
    {
        public static EOTS_InputManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
        }

        private void Update()
        {

                // Debug/dev features
                InputHelpers.FKeyInputs();
        }
    }
}
