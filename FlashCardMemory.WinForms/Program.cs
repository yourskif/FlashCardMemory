using System;
using System.Windows.Forms;
using FlashCardMemory.Persistence.Data;              // DbContext
using Microsoft.EntityFrameworkCore;                 // DbContextOptionsBuilder
using FlashCardMemory.WinForms.Configuration;        // AppSettings, SettingsManager
using Domain.Entities;

namespace FlashCardMemory.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Налаштування DbContext
            var options = new DbContextOptionsBuilder<FlashcardsDbContext>()
                .Options;

            using var db = new FlashcardsDbContext(options);

            // 2. Створюємо БД, якщо немає
            db.Database.EnsureCreated();

            // 3. Завантажуємо appsettings.json
            var settings = SettingsManager.Load();

            // 4. Запускаємо форму логіну як діалог
            using var loginForm = new LoginForm(db, settings);

            var result = loginForm.ShowDialog();

            if (result != DialogResult.OK)
            {
                // Якщо користувач натиснув Cancel → вихід
                return;
            }

            // 5. Отримуємо результат логіну
            User? loggedInUser = loginForm.LoggedInUser;
            bool isGlobalAdmin = loginForm.IsGlobalAdmin;

            // 6. Запускаємо головну форму
            Application.Run(
                new MainForm(
                    db,
                    loggedInUser,
                    settings,
                    isGlobalAdmin
                ));
        }
    }
}
