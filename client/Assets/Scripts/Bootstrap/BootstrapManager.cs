using UnityEngine;

namespace ProjectEclipse.Bootstrap
{
    /// <summary>
    /// Bootstrap entry point for Project Eclipse.
    /// Responsible for initializing core services before the game begins.
    /// TODO Sprint 002: Implement service locator / dependency injection
    /// TODO Sprint 002: Initialize addressables
    /// TODO Sprint 002: Initialize input system
    /// TODO Sprint 002: Initialize networking
    /// </summary>
    public class BootstrapManager : MonoBehaviour
    {
        private void Awake()
        {
            // TODO: Initialize core game systems
            Debug.Log("[Bootstrap] Project Eclipse initializing...");
        }
    }
}
