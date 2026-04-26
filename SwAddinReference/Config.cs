using System;
using System.Configuration;
using System.IO;
using System.Reflection;

namespace SwAddinReference
{
    internal static class Config
    {
        private static readonly Lazy<KeyValueConfigurationCollection> _appSettings =
            new Lazy<KeyValueConfigurationCollection>(LoadAppSettings);

        public static string TemplatePath => Get("TemplatePath", DefaultTemplatePath);
        public static string OutputPath   => Get("OutputPath",   DefaultOutputPath);

        // ConfigurationManager.AppSettings reads from the entry assembly's config (SLDWORKS.exe.config)
        // when the add-in is loaded by SolidWorks, so we open the DLL's own .config explicitly.
        private static KeyValueConfigurationCollection LoadAppSettings()
        {
            var dll = Assembly.GetExecutingAssembly().Location;
            var config = ConfigurationManager.OpenExeConfiguration(dll);
            return config.AppSettings.Settings;
        }

        private static string Get(string key, string fallback)
        {
            try
            {
                var entry = _appSettings.Value[key];
                var value = entry?.Value;
                if (string.IsNullOrWhiteSpace(value))
                    return fallback;
                return Environment.ExpandEnvironmentVariables(value);
            }
            catch
            {
                return fallback;
            }
        }

        private static string AssemblyDir =>
            Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        // Repo root = nearest ancestor of the DLL that contains a 'samples' folder.
        // Lets the add-in find samples\Box.SLDPRT and use <root>\out for Pack and Go,
        // whether the DLL is in bin\Debug during development or in a flat install layout.
        private static string RepoRoot
        {
            get
            {
                var dir = new DirectoryInfo(AssemblyDir);
                for (int i = 0; i < 6 && dir != null; i++, dir = dir.Parent)
                {
                    if (Directory.Exists(Path.Combine(dir.FullName, "samples")))
                        return dir.FullName;
                }
                return null;
            }
        }

        private static string DefaultTemplatePath =>
            Path.Combine(RepoRoot ?? AssemblyDir, "samples", "Box.SLDPRT");

        private static string DefaultOutputPath =>
            Path.Combine(RepoRoot ?? AssemblyDir, "out");
    }
}
