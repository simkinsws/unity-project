using System;

namespace ProjectEclipse.Client
{
    public static class AppContainer
    {
        private static VContainer.IObjectResolver? _resolver;
        public static void SetResolver(VContainer.IObjectResolver? resolver) => _resolver = resolver;
        public static T? Resolve<T>() where T : class
        {
            return _resolver?.Resolve(typeof(T)) as T;
        }
    }
}
