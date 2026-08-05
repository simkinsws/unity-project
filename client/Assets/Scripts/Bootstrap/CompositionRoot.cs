using System;
using UnityEngine;
using VContainer.Unity;
using VContainer;

namespace ProjectEclipse.Client
{
    // Composition root: single lifetime scope that registers services into the DI container.
    // This replaces earlier manual/fallback wiring and is the single point of truth for runtime services.
    public class CompositionRoot : LifetimeScope
    {
        protected override void Configure(ContainerBuilder builder)
        {
            // Save service
            builder.RegisterInstance<ProjectEclipse.ClientFramework.Save.ISaveService>(new ProjectEclipse.ClientFramework.Save.LocalFileSaveService(Application.persistentDataPath));

            // Time
            builder.RegisterInstance<ProjectEclipse.ClientFramework.Time.IClock>(new ProjectEclipse.ClientFramework.Time.SystemClock());

            // Player profile
            builder.Register<ProjectEclipse.ClientFramework.Player.IPlayerProfileRepository, ProjectEclipse.ClientFramework.Player.LocalPlayerProfileRepository>();
            builder.Register<ProjectEclipse.ClientFramework.Player.IPlayerProfileService, ProjectEclipse.ClientFramework.Player.PlayerProfileService>();

            // Preferences
            builder.Register<ProjectEclipse.ClientFramework.Preferences.IPreferencesRepository, ProjectEclipse.ClientFramework.Preferences.LocalPreferencesRepository>();
            builder.Register<ProjectEclipse.ClientFramework.Preferences.PreferencesService, ProjectEclipse.ClientFramework.Preferences.PreferencesService>();

            // Session
            builder.Register<ProjectEclipse.ClientFramework.Session.ISessionRepository, ProjectEclipse.ClientFramework.Session.LocalSessionRepository>();
            builder.Register<ProjectEclipse.ClientFramework.Session.ISessionManager, ProjectEclipse.ClientFramework.Session.SessionManager>();

            // Configuration
            builder.Register<ProjectEclipse.ClientFramework.Configuration.IConfigurationRepository, ProjectEclipse.ClientFramework.Configuration.LocalConfigurationRepository>();
            builder.Register<ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService, ProjectEclipse.ClientFramework.Configuration.RuntimeConfigurationService>();

            // Console
            builder.Register<ProjectEclipse.ClientFramework.Console.CommandRegistry, ProjectEclipse.ClientFramework.Console.CommandRegistry>();
            builder.Register<ProjectEclipse.ClientFramework.Console.ConsoleEngine, ProjectEclipse.ClientFramework.Console.ConsoleEngine>();

            // Device info
            builder.Register<ProjectEclipse.ClientFramework.Device.IDeviceInfoService, ProjectEclipse.ClientFramework.Device.DeviceInfoService>();

            // Feature flags
            builder.Register<ProjectEclipse.ClientFramework.FeatureFlags.IFeatureFlagRepository, ProjectEclipse.ClientFramework.FeatureFlags.LocalFeatureFlagRepository>();
            builder.Register<ProjectEclipse.ClientFramework.FeatureFlags.FeatureFlagService, ProjectEclipse.ClientFramework.FeatureFlags.FeatureFlagService>();

            // Analytics
            builder.Register<ProjectEclipse.ClientFramework.Analytics.IAnalyticsService, ProjectEclipse.ClientFramework.Analytics.LocalAnalyticsService>();

            // Version manager
            builder.Register<ProjectEclipse.ClientFramework.Version.IVersionService, ProjectEclipse.ClientFramework.Version.VersionService>();

            // Register other services as needed
        }
    }
}
