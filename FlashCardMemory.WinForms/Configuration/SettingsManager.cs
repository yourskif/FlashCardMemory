using System;
using System.IO;
using System.Text.Json;

namespace FlashCardMemory.WinForms.Configuration
{
    /// <summary>
    /// Відповідає за завантаження/збереження AppSettings з/в appsettings.json.
    /// </summary>
    public static class SettingsManager
    {
        private static readonly string SettingsFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        public static AppSettings Load()
        {
            if (!File.Exists(SettingsFilePath))
            {
                // Якщо файлу немає — повертаємо дефолтні налаштування
                return new AppSettings();
            }

            try
            {
                var json = File.ReadAllText(SettingsFilePath);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);
                return settings ?? new AppSettings();
            }
            catch
            {
                // При помилці парсингу — теж дефолт
                return new AppSettings();
            }
        }

        public static void Save(AppSettings settings)
        {
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(SettingsFilePath, json);
        }
    }
}
