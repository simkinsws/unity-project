using UnityEngine;

namespace ProjectEclipse.Client
{
    public class SessionLifecycle : MonoBehaviour
    {
        private ProjectEclipse.ClientFramework.Session.ISessionManager? _sessionManager;

        private void Awake()
        {
            _sessionManager = ProjectEclipse.ClientFramework.Session.SessionManagerLocator.Current;
        }

        private void Start()
        {
            // If a session manager exists and there's a loaded player, start a session. CompositionRoot should ensure the player profile exists.
            // CompositionRoot sets up SessionManagerLocator.Current so this will work at runtime.
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (_sessionManager == null) return;
            if (pauseStatus)
            {
                _sessionManager.Pause();
            }
            else
            {
                _sessionManager.Resume();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (_sessionManager == null) return;
            if (!hasFocus)
            {
                _sessionManager.Pause();
            }
            else
            {
                _sessionManager.Resume();
            }
        }

        private void OnApplicationQuit()
        {
            _sessionManager?.EndSession();
        }
    }
}
