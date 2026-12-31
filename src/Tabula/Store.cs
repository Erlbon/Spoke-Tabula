// Licensed under the Apache License 2.0.
// What Tabula remembers: the board files added. In settings.json in Tabula's own folder.
using System;
using System.IO;
using System.Text.Json;
using Roda.Common;

namespace Tabula
{
    public sealed class Store
    {
        /// <summary>A check gives a file of its own, so that it never writes the real one.</summary>
        public static string FilePath
        {
            get => field ??= Path.Combine(
                RodaSettings.ProgramFolder("Tabula", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Spoke-Tabula")), "settings.json");
            set;
        }

        public string[] BoardFiles { get; set; } = { };

        public static Store Load()
        {
            try { return File.Exists(FilePath) ? JsonSerializer.Deserialize<Store>(File.ReadAllText(FilePath)) ?? new Store() : new Store(); }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException) { return new Store(); }
        }

        /// <summary>Returns why it could not be saved, or null.</summary>
        public string? Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
                File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
                return null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException) { return ex.Message; }
        }
    }
}
