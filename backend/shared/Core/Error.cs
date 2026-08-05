namespace ProjectEclipse.Core;

/// <summary>Represents a domain or application error with a stable code and a human-readable message.</summary>
public sealed record Error(string Code, string Message)
{
    /// <summary>A shared "no error" sentinel used by successful results.</summary>
    public static readonly Error None = new(string.Empty, string.Empty);
}
