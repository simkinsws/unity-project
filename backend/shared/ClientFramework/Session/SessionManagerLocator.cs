using System;

namespace ProjectEclipse.ClientFramework.Session
{
    /// <summary>
    /// Simple static locator used by Unity-side MonoBehaviours to access the SessionManager created by CompositionRoot.
    /// This is a pragmatic integration point to avoid a heavy DI requirement inside small MonoBehaviours.
    /// </summary>
    public static class SessionManagerLocator
    {
        public static ISessionManager? Current { get; set; }
    }
}
