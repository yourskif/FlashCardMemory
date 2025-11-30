using System;
using System.Windows.Forms;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.WinForms.Configuration;

namespace FlashCardMemory.WinForms
{
    public partial class MainForm : Form
    {
        private readonly FlashcardsDbContext _db;
        private readonly User? _currentUser;
        private readonly AppSettings _settings;
        private readonly bool _isGlobalAdmin;

        // Поточний фактор інтервалів (живе поки запущений додаток)
        private double _currentIntervalFactor;

        public MainForm(
            FlashcardsDbContext db,
            User? currentUser,
            AppSettings settings,
            bool isGlobalAdmin)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _currentUser = currentUser; // може бути null у режимі глобального адміна
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _isGlobalAdmin = isGlobalAdmin;

            // Початкове значення — з appsettings.json
            _currentIntervalFactor = _settings.DefaultIntervalFactor <= 0
                ? 1.0
                : _settings.DefaultIntervalFactor;

            InitializeComponent();

            if (_currentUser is not null)
            {
                Text = $"FlashCardMemory — {_currentUser.Name}";
                lblHello.Text = $"Вітаємо, {_currentUser.Name}!";

                btnTrainingMode.Enabled = true;
                btnAdminMode.Enabled = true;
            }
            else
            {
                Text = "FlashCardMemory — Адміністратор";
                lblHello.Text = "Режим глобального адміністратора";

                // Без поточного User'а навчання і картки недоступні
                btnTrainingMode.Enabled = false;
                btnAdminMode.Enabled = false;
            }

            // Кнопка роботи з користувачами видна тільки глобальному адміну
            btnUsersAdmin.Visible = _isGlobalAdmin;
            btnUsersAdmin.Enabled = _isGlobalAdmin;
        }

        private void btnTrainingMode_Click(object sender, EventArgs e)
        {
            if (_currentUser is null)
            {
                MessageBox.Show(
                    "Режим навчання доступний тільки для звичайного користувача.",
                    "Недоступно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // Передаємо поточний фактор у форму опцій
            using var optionsForm = new TrainingOptionsForm(_currentIntervalFactor);

            if (optionsForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            var mode = optionsForm.SelectedMode;

            // Оновлюємо поточний фактор тим, що вибрав користувач
            _currentIntervalFactor = optionsForm.IntervalFactor;

            using var trainingForm = new TrainingForm(
                _db,
                _currentUser,
                mode,
                _currentIntervalFactor);

            trainingForm.ShowDialog(this);
        }

        private void btnAdminMode_Click(object sender, EventArgs e)
        {
            if (_currentUser is null)
            {
                MessageBox.Show(
                    "Адмін-режим по картках доступний тільки для звичайного користувача.",
                    "Недоступно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using var adminForm = new AdminForm(_db, _currentUser);
            adminForm.ShowDialog(this);
        }

        private void btnUsersAdmin_Click(object sender, EventArgs e)
        {
            if (!_isGlobalAdmin)
            {
                MessageBox.Show(
                    "У вас немає прав для роботи з користувачами.",
                    "Доступ заборонено",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var usersForm = new UsersAdminForm(_db);
            usersForm.ShowDialog(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            // Просто закриваємо головну форму.
            // Завдяки зміні в Program.cs після цього знову з’явиться форма "Вхід".
            Close();
        }
    }
}
