using System;

namespace ProjectEclipse.ClientFramework.Time
{
    public interface IClock
n    {
        DateTimeOffset UtcNow { get; }
    }
}
