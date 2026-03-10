using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace ConfigVersionUpdater
{
    /// <summary>
    /// Searches a directory tree for known config files and replaces version strings within them
    /// </summary>
    public class VersionReplacer
    {
        private readonly string _directory;
        private readonly string _oldVersion;
        private readonly string _newVersion;
        private static readonly Regex[] FilePatterns =
        [
            new(@"^app\.config$", RegexOptions.IgnoreCase),
            new(@"^web\.config$", RegexOptions.IgnoreCase),
            new(@"^web\..+\.config$", RegexOptions.IgnoreCase),
            new(@"^appsettings\.json$", RegexOptions.IgnoreCase),
            new(@"^\.env$", RegexOptions.IgnoreCase),
            new(@"^config\..+\.env$", RegexOptions.IgnoreCase),
        ];

        public VersionReplacer(string directory, string oldVersion, string newVersion)
        {
            _directory = directory ?? throw new ArgumentNullException(nameof(directory));
            _oldVersion = oldVersion ?? throw new ArgumentNullException(nameof(oldVersion));
            _newVersion = newVersion ?? throw new ArgumentNullException(nameof(newVersion));
        }

        public IReadOnlyList<string> Run()
        {
            if (!Directory.Exists(_directory))
                throw new DirectoryNotFoundException($"Directory not found: {_directory}");

            var updatedFiles = new List<string>();

            foreach (string filePath in Directory.EnumerateFiles(_directory, "*", SearchOption.AllDirectories))
            {
                if (IsTargetFile(Path.GetFileName(filePath)) && TryUpdateFile(filePath))
                    updatedFiles.Add(filePath);
            }

            return updatedFiles;
        }

        private static bool IsTargetFile(string fileName)
        {
            foreach (Regex pattern in FilePatterns)
            {
                if (pattern.IsMatch(fileName))
                    return true;
            }

            return false;
        }

        private bool TryUpdateFile(string filePath)
        {
            string original = File.ReadAllText(filePath);
            string updated = ApplyReplacements(original);

            if (string.Equals(original, updated, StringComparison.Ordinal))
                return false;

            File.WriteAllText(filePath, updated);
            return true;
        }

        /// <summary>
        /// Applies all format-specific version replacements to the raw file content.
        /// Replacements are case-sensitive and target exact key/value patterns per format.
        /// </summary>
        /// <param name="content">The raw text content of the config file.</param>
        /// <returns>The transformed content with all matching version strings replaced.</returns>
        private string ApplyReplacements(string content)
        {
            //XML (app.config / web.config):
            content = content.Replace(
                $"<add key=\"version\" value=\"{_oldVersion}\" />",
                $"<add key=\"version\" value=\"{_newVersion}\" />"
            );

            //JSON (appsettings.json):
            content = content.Replace(
                $"\"Version\": \"{_oldVersion}\"",
                $"\"Version\": \"{_newVersion}\""
            );

            //Env (*.env / React):
            content = content.Replace(
                $"REACT_APP_VERSION = \"{_oldVersion}\"",
                $"REACT_APP_VERSION = \"{_newVersion}\""
            );

            return content;
        }
    }
}