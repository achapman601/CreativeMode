using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace eots.bepinex.mod.Managers
{
    public class CreativeModeManager : MonoBehaviour
    {
        
        private bool isEnabled = false;

        // Subscribed processes
        private readonly List<ICreativeProcess> processes = new List<ICreativeProcess>();

        // Player reference (can be overridden externally)
        public Transform PlayerTransform { get; set; }

        // Subscribe a process
        public void Subscribe(ICreativeProcess process)
        {
            if (!processes.Contains(process))
                processes.Add(process);

            // If already enabled, immediately run it
            if (isEnabled && PlayerTransform != null)
                process.Execute(PlayerTransform, 0);
        }

        // Unsubscribe a process
        public void Unsubscribe(ICreativeProcess process)
        {
            if (processes.Contains(process))
                processes.Remove(process);
        }

        // Toggle creative mode globally
        public void SetEnabled(bool enabled)
        {
            if (isEnabled == enabled) return;

            isEnabled = enabled;

            if (isEnabled)
            {
                // Run all processes
                foreach (var process in processes)
                {
                    if (PlayerTransform != null)
                        process.Execute(PlayerTransform, 0);
                }
            }
            else
            {
                // Optionally clear or stop processes here
                // (depends on whether you want them paused or removed)
            }
        }

        // Example: trigger from Update for testing
        private void Update()
        {
            if (isEnabled && PlayerTransform != null)
            {
                foreach (var process in processes)
                {
                    process.Execute(PlayerTransform, 0);
                }
            }
        }
    }

}
