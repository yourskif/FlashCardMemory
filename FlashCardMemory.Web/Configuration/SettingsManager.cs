using System;
using System.IO;
using System.Text.Json;

namespace FlashCardMemory.Web.Configuration
{
    /// <summary>
    /// Завантаження / збереження AppSettings з файлу wwwroot/settings-app.json.
    /// Аналог WinForms SettingsManager, але для вебу.
    /// </summary>
    public static class SettingsManager
    {
        // Контент-рут веб-додатку (папка проекту FlashCardMemory.Web)
        private static readonly string SettingsFilePath =
            Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "settings-app.json");

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(SettingsFilePath))
                {
                    // Якщо файлу нема – створюємо з дефолтами
                    var defaults = new AppSettings();
                    Save(defaults);
                    return defaults;
                }

                var json = File.ReadAllText(SettingsFilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);

                return settings ?? new AppSettings();
            }
            catch
            {
                // При будь-якій помилці – дефолтні налаштування
                return new AppSettings();
            }
        }

        public static void Save(AppSettings settings)
        {
            // Гарантуємо, що папка wwwroot існує
            var dir = Path.GetDirectoryName(SettingsFilePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonSerializer.Serialize(settings, JsonOptions);
            File.WriteAllText(SettingsFilePath, json);
        }
    }
}
