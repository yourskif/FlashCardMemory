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

            // 4. Основний цикл: Вхід -> Головна форма -> знову Вхід
            while (true)
            {
                // 4.1. Показуємо форму логіну
                using (var loginForm = new LoginForm(db, settings))
                {
                    var result = loginForm.ShowDialog();

                    if (result != DialogResult.OK)
                    {
                        // Якщо користувач натиснув "Скасувати" у вікні входу — виходимо з програми
                        break;
                    }

                    // 4.2. Отримуємо результат логіну
                    User? loggedInUser = loginForm.LoggedInUser;
                    bool isGlobalAdmin = loginForm.IsGlobalAdmin;

                    // 4.3. Показуємо головну форму як діалог
                    using (var mainForm = new MainForm(
                        db,
                        loggedInUser,
                        settings,
                        isGlobalAdmin))
                    {
                        // Тут користувач може:
                        //  - тренуватися,
                        //  - працювати з картками,
                        //  - керувати користувачами,
                        //  - натиснути "Закрити" (просто Close()).
                        mainForm.ShowDialog();
                    }

                    // Після закриття MainForm цикл while продовжується,
                    // і знову показується LoginForm (вікно "Вхід").
                }
            }
        }
    }
}
