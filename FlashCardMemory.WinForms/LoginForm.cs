using System;
using System.Linq;
using System.Windows.Forms;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;
using FlashCardMemory.WinForms.Configuration;

namespace FlashCardMemory.WinForms
{
    public partial class LoginForm : Form
    {
        private FlashcardsDbContext _db = null!;
        private AppSettings _settings = null!;

        public User? LoggedInUser { get; private set; }
        public bool IsGlobalAdmin { get; private set; }
        public AppSettings Settings => _settings;

        // Порожній конструктор для дизайнера
        public LoginForm()
        {
            InitializeComponent();
        }

        // Робочий конструктор – викликається з Program.cs
        public LoginForm(FlashcardsDbContext db, AppSettings settings) : this()
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            rbUser.Checked = true;
            UpdateVisibleControls();
        }

        // Переключення радіокнопок
        private void rbUser_CheckedChanged(object sender, EventArgs e) => UpdateVisibleControls();
        private void rbAdmin_CheckedChanged(object sender, EventArgs e) => UpdateVisibleControls();

        // Показ/приховування полів
        private void UpdateVisibleControls()
        {
            bool isUser = rbUser.Checked;

            lblUserName.Visible = txtUserName.Visible = isUser;

            lblAdminLogin.Visible =
                txtAdminLogin.Visible =
                lblAdminPassword.Visible =
                txtAdminPassword.Visible = !isUser;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (rbUser.Checked)
            {
                LoginAsUser();
            }
            else
            {
                LoginAsAdmin();
            }
        }

        // 🔹 Вхід як звичайний користувач
        private void LoginAsUser()
        {
            var name = txtUserName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Введіть ім’я користувача.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var user = _db.Users.FirstOrDefault(u => u.Name == name);

            if (user == null)
            {
                user = new User { Name = name };
                _db.Users.Add(user);
                _db.SaveChanges();

                MessageBox.Show(
                    $"Створено нового користувача: {name}",
                    "Реєстрація",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"Ласкаво просимо, {name}!",
                    "Вхід",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            LoggedInUser = user;
            IsGlobalAdmin = false;

            DialogResult = DialogResult.OK;
        }

        // 🔹 Вхід як глобальний адміністратор
        private void LoginAsAdmin()
        {
            var login = txtAdminLogin.Text.Trim();
            var password = txtAdminPassword.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Введіть логін і пароль адміністратора.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.Equals(login, _settings.GlobalAdminLogin, StringComparison.OrdinalIgnoreCase) &&
                password == _settings.GlobalAdminPassword)
            {
                LoggedInUser = null;
                IsGlobalAdmin = true;

                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(
                    "Невірний логін або пароль адміністратора.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
