using System;
using UnityEngine;

namespace ProjectEclipse.VContainerShim.Unity
{
    // Minimal in-repo shim of VContainer LifetimeScope to provide DI wiring until the
    // official VContainer package is adopted. Replace this shim with the official package
    // by updating Packages/manifest.json and removing this directory.
    public abstract class LifetimeScope : MonoBehaviour
    {
        private ProjectEclipse.VContainerShim.Container? _container;

        protected virtual void Awake()
        {
            var builder = new ProjectEclipse.VContainerShim.ContainerBuilder();
            try
            {
                Configure(builder);
            }
            catch (Exception ex)
            {
                Debug.LogError("Error during DI configuration: " + ex);
            }

            _container = builder.Build();
            // expose resolver globally
            ProjectEclipse.Client.AppContainer.SetResolver(_container);
        }

        protected virtual void Configure(ProjectEclipse.VContainerShim.ContainerBuilder builder)
        {
            // override in subclasses
        }

        protected virtual void OnDestroy()
        {
            _container?.Dispose();
            ProjectEclipse.Client.AppContainer.SetResolver(null);
        }
    }
}
