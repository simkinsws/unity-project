namespace ProjectEclipse.Utilities.Helpers;

/// <summary>
/// Generates unique identifiers.
/// TODO Sprint 002: replace <see cref="Guid.NewGuid"/> with a distributed,
/// sortable id scheme (e.g. Snowflake / ULID) suited to sharded databases.
/// </summary>
public static class IdGenerator
{
    public static Guid NewId() => Guid.NewGuid();
}
