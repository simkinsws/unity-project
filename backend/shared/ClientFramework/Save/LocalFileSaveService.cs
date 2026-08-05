using System;
using System.IO;

namespace ProjectEclipse.ClientFramework.Save
{
    /// <summary>
    /// Local file-system save provider for desktop and mobile development. Stores data under
    /// %APPDATA%/ProjectEclipse/ (Windows) or platform-appropriate locations.
    /// This implementation is synchronous and simple; replace with async/cloud/encrypted versions later.
    /// </summary>
    public sealed class LocalFileSaveService : ISaveService
    {
        private readonly string _basePath;

        public LocalFileSaveService(string? basePath = null)
        {
            _basePath = basePath ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectEclipse", "saves");
            Directory.CreateDirectory(_basePath);
        }

        private string PathFor(string key) => Path.Combine(_basePath, SanitizeKey(key) + ".dat");

        private static string SanitizeKey(string key)
        {
            foreach (var c in Path.GetInvalidFileNameChars()) key = key.Replace(c, '_');
            return key;
        }

        public bool HasSave(string key) => File.Exists(PathFor(key));

        public void Save(string key, byte[] data)
        {
            File.WriteAllBytes(PathFor(key), data);
        }

        public byte[]? Load(string key)
        {
            var p = PathFor(key);
            if (!File.Exists(p)) return null;
            return File.ReadAllBytes(p);
        }

        public void Delete(string key)
        {
            var p = PathFor(key);
            if (File.Exists(p)) File.Delete(p);
        }
    }
}
