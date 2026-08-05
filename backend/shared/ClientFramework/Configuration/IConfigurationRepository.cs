using System;

namespace ProjectEclipse.ClientFramework.Configuration
{
    public interface IConfigurationRepository
    {
        RuntimeConfiguration? Load();
        void Save(RuntimeConfiguration config);
        void Delete();
    }
}
