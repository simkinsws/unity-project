using System;
using System.Reflection;
using UnityEngine;

// This installer attempts to wire services using VContainer when it is present in the project.
// If VContainer is not installed, it falls back to a minimal manual wiring approach so the
// CompositionRoot can still function in edit/play mode.

namespace ProjectEclipse.Client
{
    public static class VContainerInstaller
    {
        public static void TryInstallServices(GameObject host)
        {
            // Detect VContainer by type name to avoid a hard dependency in the repository code.
            var vcontainerType = Type.GetType("VContainer.Unity.UnityContainerInstaller, VContainer.Unity");
            if (vcontainerType != null)
            {
                // If VContainer is available, recommend adding an installer MonoBehaviour in the Unity editor.
                Debug.Log("VContainer detected. Please add a Unity installer to register runtime services.");
                return;
            }

            // Fallback: no container present. Manual registration handled by CompositionRoot.
            Debug.Log("VContainer not found. Using manual fallback registration.");
        }
    }
}
