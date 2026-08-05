using System;
using System.IO;

namespace ProjectEclipse.Client
{
    public static class GitInfo
    {
        public static string GetShortCommit()
        {
            try
            {
                // Prefer environment variable (CI). Fall back to .git HEAD resolution.
                var env = Environment.GetEnvironmentVariable("GIT_COMMIT");
                if (!string.IsNullOrEmpty(env)) return ShortSha(env);

                var dir = Directory.GetCurrentDirectory();
                var gitHead = Path.Combine(dir, ".git", "HEAD");
                if (!File.Exists(gitHead)) return "unknown";
                var head = File.ReadAllText(gitHead).Trim();
                if (head.StartsWith("ref: "))
                {
                    var @ref = head.Substring(5).Trim();
                    var refPath = Path.Combine(dir, ".git", @ref.Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(refPath))
                    {
                        var sha = File.ReadAllText(refPath).Trim();
                        return ShortSha(sha);
                    }
                }
                else
                {
                    return ShortSha(head);
                }
            }
            catch
            {
            }
            return "unknown";
        }

        private static string ShortSha(string sha)
        {
            if (string.IsNullOrEmpty(sha)) return "";
            return sha.Length > 8 ? sha.Substring(0, 8) : sha;
        }
    }
}
