namespace ProjectEclipse.Utilities.Guards;

/// <summary>Lightweight argument-validation guards.</summary>
public static class Guard
{
    public static T NotNull<T>(T? value, string paramName) where T : class
        => value ?? throw new ArgumentNullException(paramName);

    public static string NotNullOrWhiteSpace(string? value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Value cannot be null or whitespace.", paramName);
        }

        return value;
    }

    public static IReadOnlyCollection<T> NotEmpty<T>(IReadOnlyCollection<T>? value, string paramName)
    {
        if (value is null || value.Count == 0)
        {
            throw new ArgumentException("Collection cannot be null or empty.", paramName);
        }

        return value;
    }
}
