using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace VContainer
{
    // Very small container for project-local DI. Intended as a temporary shim that
    // mimics a subset of VContainer/VContainer.Unity used by this repository.
    public sealed class ContainerBuilder
    {
        private readonly List<Action<Container>> _registrations = new List<Action<Container>>();

        public void RegisterInstance<T>(T instance) where T : class
        {
            _registrations.Add(c => c.RegisterInstance(typeof(T), instance));
        }

        public void Register<TInterface, TImpl>() where TImpl : TInterface
        {
            _registrations.Add(c => c.Register(typeof(TInterface), typeof(TImpl)));
        }

        public Container Build()
        {
            var c = new Container();
            foreach (var r in _registrations) r(c);
            c.BuildTopLevel();
            return c;
        }
    }

    public sealed class Container : IDisposable, IObjectResolver
    {
        private readonly Dictionary<Type, object?> _instances = new Dictionary<Type, object?>();
        private readonly Dictionary<Type, Type> _typeMap = new Dictionary<Type, Type>();

        internal void RegisterInstance(Type t, object instance)
        {
            _instances[t] = instance;
        }

        internal void Register(Type iface, Type impl)
        {
            _typeMap[iface] = impl;
        }

        internal void BuildTopLevel()
        {
            // instantiate any types registered directly as implementations that have parameterless constructors
            foreach (var kv in _typeMap.ToList())
            {
                var iface = kv.Key;
                var impl = kv.Value;
                if (!_instances.ContainsKey(iface))
                {
                    var inst = CreateInstance(impl);
                    _instances[iface] = inst;
                }
            }
        }

        private object? CreateInstance(Type impl)
        {
            try
            {
                var ctors = impl.GetConstructors(BindingFlags.Public | BindingFlags.Instance).OrderByDescending(c => c.GetParameters().Length).ToArray();
                foreach (var ctor in ctors)
                {
                    var ps = ctor.GetParameters();
                    var args = new object?[ps.Length];
                    var ok = true;
                    for (int i = 0; i < ps.Length; i++)
                    {
                        var p = ps[i].ParameterType;
                        var resolved = Resolve(p);
                        if (resolved == null && !p.IsClass)
                        {
                            ok = false; break;
                        }
                        args[i] = resolved;
                    }
                    if (!ok) continue;
                    return Activator.CreateInstance(impl, args);
                }

                // fallback to parameterless
                return Activator.CreateInstance(impl);
            }
            catch
            {
                return null;
            }
        }

        public object? Resolve(Type t)
        {
            if (_instances.TryGetValue(t, out var inst)) return inst;
            if (_typeMap.TryGetValue(t, out var impl))
            {
                var created = CreateInstance(impl);
                _instances[t] = created;
                return created;
            }
            // if asking for concrete type, attempt to create
            if (!t.IsInterface && !t.IsAbstract)
            {
                var created = CreateInstance(t);
                _instances[t] = created;
                return created;
            }
            return null;
        }

        public T? Resolve<T>() where T : class
        {
            return Resolve(typeof(T)) as T;
        }

        public void Dispose()
        {
            _instances.Clear();
            _typeMap.Clear();
        }
    }

    public interface IObjectResolver
    {
        object? Resolve(Type t);
        T? Resolve<T>() where T : class;
    }
}
