namespace ProjectEclipse.ClientFramework.Save
{
    /// <summary>
    /// Abstract save service interface. Implementations may provide local, encrypted, or cloud backends.
    /// This is intentionally minimal for Sprint 002; no gameplay save logic is included here.
    /// </summary>
    public interface ISaveService
    {
        bool HasSave(string key);
        void Save(string key, byte[] data);
        byte[]? Load(string key);
        void Delete(string key);
    }
}
