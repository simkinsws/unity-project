using System;

namespace ProjectEclipse.Client
{
    public static class AppContainer
    {
        private static object? _resolver;
        public static void SetResolver(object? resolver) => _resolver = resolver;
        public static T? Resolve<T>() where T : class
        {
            if (_resolver == null) return null;
            try
            {
                var method = _resolver.GetType().GetMethod("Resolve", new Type[] { typeof(Type) });
                if (method != null)
                {
                    var res = method.Invoke(_resolver, new object[] { typeof(T) });
                    return res as T;
                }
                // try generic Resolve<T>()
                var gen = _resolver.GetType().GetMethod("Resolve", Type.EmptyTypes);
                if (gen != null)
                {
                    var g = gen.MakeGenericMethod(typeof(T));
                    var res = g.Invoke(_resolver, null);
                    return res as T;
                }
            }
            catch
            {
            }
            return null;
        }
    }
}
