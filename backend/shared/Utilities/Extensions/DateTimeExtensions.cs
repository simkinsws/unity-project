namespace ProjectEclipse.Utilities.Extensions;

/// <summary>Common date/time helpers.</summary>
public static class DateTimeExtensions
{
    public static long ToUnixTimestamp(this DateTimeOffset value) => value.ToUnixTimeSeconds();

    public static bool IsExpired(this DateTimeOffset expiry) => expiry <= DateTimeOffset.UtcNow;
}
