// Licensed under the Apache License 2.0.
// Roda's look and language, read from Roda's settings.json (from Spoke-Aedilis, same owner). No Roda means Dark and Windows' language.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;

namespace Tabula.Look
{
    public static class Palette
    {
        public static readonly FontFamily TextFont = new(new Uri(Path.Combine(AppContext.BaseDirectory, "Fonts") + Path.DirectorySeparatorChar), "./#Jost, Segoe UI");

        public static void Apply(ResourceDictionary into, bool dark)
        {
            foreach (var file in new[] { dark ? "Dark" : "MetalLight", "Page" })
                into.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri($"/Tabula;component/Look/{file}.xaml", UriKind.Relative) });
        }

        /// <summary>The text of Roda's settings file, or null. An installed Roda keeps it in Home\&lt;account&gt; beside its System folder,
        /// which the running Roda shows; otherwise it is where a Roda without a Home folder keeps it.</summary>
        public static string? RodaSettings()
        {
            var places = new List<string>();
            foreach (Process roda in Process.GetProcessesByName("Roda"))
            {
                try
                {
                    string? root = Path.GetDirectoryName(Path.GetDirectoryName(roda.MainModule?.FileName));
                    if (root != null) places.Add(Path.Combine(root, "Home", Environment.UserName, "settings.json"));
                }
                catch (System.ComponentModel.Win32Exception) { }   // another account's Roda
                catch (InvalidOperationException) { }              // it just ended
            }
            places.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Roda", "settings.json"));
            try { return places.Where(File.Exists).Select(File.ReadAllText).FirstOrDefault(); }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException) { return null; }
        }

        /// <summary>Roda's theme; without Roda, what Windows uses for programs.</summary>
        public static bool IsDark(string? settings) =>
            settings == null ? !WindowIcon.ProgramsLight : !new[] { "Light", "Ianitor Light", "Metal Light", "Wood Light" }.Contains(ValueOf(settings, "Theme"), StringComparer.OrdinalIgnoreCase);

        public static bool IsNorwegian(string? settings) =>
            settings != null ? ValueOf(settings, "Language") == "nb_NO" : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName is "nb" or "nn" or "no";

        private static string ValueOf(string json, string key) => Regex.Match(json, "\"" + key + "\"\\s*:\\s*\"([^\"]*)\"").Groups[1].Value;
    }
}
