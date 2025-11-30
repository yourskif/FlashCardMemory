using System;
using System.IO;
using System.Text.Json;

namespace FlashCardMemory.Web.Configuration
{
    /// <summary>
    /// Читання/запис файлу wwwroot/settings-app.json.
    /// Використовується і для інтервалів, і для логіна/паролю глобального адміністратора.
    /// </summary>
    public static class SettingsManager
    {
        private const string SettingsFileName = "wwwroot/settings-app.json";

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public static AppSettings Load()
        {
            if (!File.Exists(SettingsFileName))
            {
                var defaults = new AppSettings();
                Save(defaults);
                return defaults;
            }

            try
            {
                var json = File.ReadAllText(SettingsFileName);
                var settings = JsonSerializer.Deserialize<AppSettings>(json, _jsonOptions);

                settings ??= new AppSettings();
                settings.LastLoadedTime = DateTime.Now;

                return settings;
            }
            catch
            {
                return new AppSettings();
            }
        }

        public static void Save(AppSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);

            settings.LastLoadedTime = DateTime.Now;

            var json = JsonSerializer.Serialize(settings, _jsonOptions);
            File.WriteAllText(SettingsFileName, json);
        }
    }
}
