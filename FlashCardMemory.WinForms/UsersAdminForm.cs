using System;
using System.Linq;
using System.Windows.Forms;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;

namespace FlashCardMemory.WinForms
{
    public partial class UsersAdminForm : Form
    {
        private readonly FlashcardsDbContext _db;

        public UsersAdminForm(FlashcardsDbContext db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            InitializeComponent();
        }

        private void UsersAdminForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        /// <summary>
        /// Завантажити всіх користувачів у грід.
        /// Показуємо тільки Id та Name, без навігаційної властивості Cards.
        /// </summary>
        private void LoadUsers()
        {
            var users = _db.Users
                .OrderBy(u => u.Name)
                .ToList();

            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();

            // Колонка ID
            var colId = new DataGridViewTextBoxColumn
            {
                HeaderText = "ID",
                DataPropertyName = "Id",
                Width = 60,
                Name = "colId"
            };

            // Колонка Ім'я
            var colName = new DataGridViewTextBoxColumn
            {
                HeaderText = "Ім'я користувача",
                DataPropertyName = "Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                Name = "colName"
            };

            dgvUsers.Columns.Add(colId);
            dgvUsers.Columns.Add(colName);

            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;

            dgvUsers.DataSource = users;
        }

        /// <summary>
        /// Поточно вибраний користувач, або null.
        /// </summary>
        private User? GetSelectedUser()
        {
            return dgvUsers.CurrentRow?.DataBoundItem as User;
        }

        /// <summary>
        /// Додати нового користувача.
        /// </summary>
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            string? name = ShowInputDialog("Ім'я нового користувача:", "Додати користувача");
            if (string.IsNullOrWhiteSpace(name))
                return;

            name = name.Trim();

            if (_db.Users.Any(u => u.Name == name))
            {
                MessageBox.Show(
                    "Користувач з таким ім’ям вже існує.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var user = new User { Name = name };
            _db.Users.Add(user);
            _db.SaveChanges();
            LoadUsers();
        }

        /// <summary>
        /// Редагувати ім'я вибраного користувача.
        /// </summary>
        private void btnEditUser_Click(object sender, EventArgs e)
        {
            var user = GetSelectedUser();
            if (user is null)
            {
                MessageBox.Show(
                    "Виберіть користувача в таблиці.",
                    "Немає вибору",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string? newName = ShowInputDialog(
                "Нове ім'я користувача:",
                "Редагувати користувача",
                user.Name);

            if (string.IsNullOrWhiteSpace(newName))
                return;

            newName = newName.Trim();

            if (_db.Users.Any(u => u.Id != user.Id && u.Name == newName))
            {
                MessageBox.Show(
                    "Користувач з таким ім’ям вже існує.",
                    "Помилка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            user.Name = newName;
            _db.SaveChanges();
            LoadUsers();
        }

        /// <summary>
        /// Видалити користувача та всі його картки.
        /// </summary>
        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            var user = GetSelectedUser();
            if (user is null)
            {
                MessageBox.Show(
                    "Виберіть користувача в таблиці.",
                    "Немає вибору",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Видалити користувача \"{user.Name}\" разом з усіма його картками?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // Видаляємо всі картки користувача
            var cards = _db.Cards.Where(c => c.UserId == user.Id).ToList();
            _db.Cards.RemoveRange(cards);

            // Видаляємо користувача
            _db.Users.Remove(user);

            _db.SaveChanges();
            LoadUsers();
        }

        /// <summary>
        /// Оновити список.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
        }

        /// <summary>
        /// Закрити форму.
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Простий діалог вводу рядка (аналог InputBox).
        /// </summary>
        private static string? ShowInputDialog(string prompt, string title, string? defaultValue = null)
        {
            using var form = new Form();
            using var lbl = new Label();
            using var txt = new TextBox();
            using var btnOk = new Button();
            using var btnCancel = new Button();

            form.Text = title;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.ClientSize = new System.Drawing.Size(400, 150);
            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            lbl.Text = prompt;
            lbl.AutoSize = true;
            lbl.SetBounds(12, 9, 376, 20);

            txt.SetBounds(12, 40, 376, 23);
            txt.Anchor = txt.Anchor | AnchorStyles.Right;
            txt.Text = defaultValue ?? string.Empty;

            btnOk.Text = "OK";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.SetBounds(220, 80, 75, 30);

            btnCancel.Text = "Скасувати";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.SetBounds(305, 80, 83, 30);

            form.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });

            var dialogResult = form.ShowDialog();

            return dialogResult == DialogResult.OK
                ? txt.Text
                : null;
        }
    }
}
