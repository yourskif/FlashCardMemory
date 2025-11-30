using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Encodings.Web;
using System.Windows.Forms;
using Domain.Entities;
using FlashCardMemory.Persistence.Data;

namespace FlashCardMemory.WinForms
{
    public partial class AdminForm : Form
    {
        private readonly FlashcardsDbContext _db;
        private readonly User _currentUser;

        // DTO для імпорту/експорту (тільки Word + Definition)
        private sealed class CardDto
        {
            public string Word { get; set; } = string.Empty;
            public string Definition { get; set; } = string.Empty;
        }

        public AdminForm(FlashcardsDbContext db, User currentUser)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));

            InitializeComponent();

            // Показати ім'я користувача в заголовку
            Text = $"Адмін-режим — {_currentUser.Name}";

            if (cmbFilter.SelectedIndex < 0)
            {
                cmbFilter.SelectedIndex = 0;
            }
        }

        // Викликається при завантаженні форми
        private void AdminForm_Load(object? sender, EventArgs e)
        {
            LoadCards();
        }

        /// <summary>
        /// Будує LINQ-запит до БД з урахуванням вибраного фільтра.
        /// Працюємо тільки з картками поточного користувача.
        /// </summary>
        private IQueryable<Card> BuildCardsQuery()
        {
            var query = _db.Cards.AsQueryable();

            query = query.Where(c => c.UserId == _currentUser.Id);

            var now = DateTime.UtcNow;
            var today = now.Date;
            var tomorrow = today.AddDays(1);

            var filterIndex = cmbFilter.SelectedIndex;

            switch (filterIndex)
            {
                case 1:
                    // Нові картки (Box = 0, не важкі)
                    query = query.Where(c => c.Box == 0 && !c.IsHard);
                    break;

                case 2:
                    // Важкі картки (IsHard = true)
                    query = query.Where(c => c.IsHard);
                    break;

                case 3:
                    // Картки з помилками (ErrorCount > 0)
                    query = query.Where(c => c.ErrorCount > 0);
                    break;

                case 4:
                    // Заплановані на сьогодні (NextShowTime в межах сьогодні)
                    query = query.Where(c =>
                        !c.IsHard &&
                        c.NextShowTime >= today &&
                        c.NextShowTime < tomorrow);
                    break;

                case 0:
                default:
                    // Усі картки (без додаткових фільтрів)
                    break;
            }

            return query.OrderBy(c => c.Id);
        }

        /// <summary>
        /// Завантажує картки з бази і прив'язує їх до DataGridView.
        /// </summary>
        private void LoadCards()
        {
            var cards = BuildCardsQuery().ToList();
            dgvCards.AutoGenerateColumns = true;
            dgvCards.ReadOnly = true;
            dgvCards.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCards.MultiSelect = false;
            dgvCards.DataSource = cards;
        }

        /// <summary>
        /// Повертає поточну вибрану картку з DataGridView, або null.
        /// </summary>
        private Card? GetSelectedCard()
        {
            return dgvCards.CurrentRow?.DataBoundItem as Card;
        }

        /// <summary>
        /// Кнопка "Оновити" — заново завантажує карти з БД.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadCards();
        }

        /// <summary>
        /// Зміна фільтра у ComboBox — просто перевантажити дані.
        /// </summary>
        private void cmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadCards();
        }

        /// <summary>
        /// Кнопка "Видалити" — видаляє вибрану картку після підтвердження.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            var card = GetSelectedCard();
            if (card is null)
            {
                MessageBox.Show(
                    "Виберіть картку в таблиці, яку потрібно видалити.",
                    "Немає вибраної картки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            var result = MessageBox.Show(
                $"Дійсно видалити картку #{card.Id} ({card.Word})?",
                "Підтвердження видалення",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            _db.Cards.Remove(card);
            _db.SaveChanges();

            LoadCards();
        }

        /// <summary>
        /// Кнопка "Додати" — створення нової картки через CardForm.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new CardForm();

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            var card = new Card
            {
                Word = form.Word,
                Definition = form.Definition,
                Box = 0,                        // стартовий кошик
                NextShowTime = DateTime.UtcNow, // показувати вже зараз
                ErrorCount = 0,
                IsHard = false,
                UserId = _currentUser.Id
            };

            _db.Cards.Add(card);
            _db.SaveChanges();
            LoadCards();
        }

        /// <summary>
        /// Кнопка "Редагувати" — редагує вибрану картку в CardForm.
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            var card = GetSelectedCard();
            if (card is null)
            {
                MessageBox.Show(
                    "Виберіть картку для редагування.",
                    "Немає вибраної картки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using var form = new CardForm(card);

            if (form.ShowDialog(this) != DialogResult.OK)
                return;

            card.Word = form.Word;
            card.Definition = form.Definition;
            // Box, NextShowTime, ErrorCount, IsHard змінює тільки алгоритм тренування

            _db.SaveChanges();
            LoadCards();
        }

        /// <summary>
        /// Кнопка "Скинути прогрес" — повертає всі картки поточного користувача в початковий стан.
        /// </summary>
        private void btnResetProgress_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Скинути прогрес усіх карток поточного користувача?",
                "Підтвердження",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            var now = DateTime.UtcNow;

            var cards = _db.Cards
                .Where(c => c.UserId == _currentUser.Id)
                .ToList();

            if (cards.Count == 0)
            {
                MessageBox.Show(
                    "У поточного користувача немає карток.",
                    "Нічого скидати",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            foreach (var card in cards)
            {
                card.Box = 0;
                card.ErrorCount = 0;
                card.IsHard = false;
                card.NextShowTime = now;
            }

            _db.SaveChanges();
            LoadCards();

            MessageBox.Show(
                "Прогрес карток скинуто. Можна знову проходити тренування.",
                "Готово",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Кнопка "Експорт" — зберігає поточну вибірку карток у JSON.
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                FileName = "cards.json",
                Title = "Зберегти картки у JSON"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var cards = BuildCardsQuery()
                .Select(c => new CardDto
                {
                    Word = c.Word,
                    Definition = c.Definition
                })
                .ToList();

            if (cards.Count == 0)
            {
                MessageBox.Show(
                    "Немає карток для експорту.",
                    "Експорт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var json = JsonSerializer.Serialize(
                cards,
                new JsonSerializerOptions
                {
                    WriteIndented = true,
                    // Щоб українські літери не екранувались як \uXXXX
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

            try
            {
                File.WriteAllText(sfd.FileName, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося записати файл:\n{ex.Message}",
                    "Помилка експорту",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"Експортовано {cards.Count} карток.",
                "Експорт завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Кнопка "Імпорт" — додає картки з JSON-файлу (Word + Definition) до поточного користувача.
        /// </summary>
        private void btnImport_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Виберіть JSON-файл з картками"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            string json;
            try
            {
                json = File.ReadAllText(ofd.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не вдалося прочитати файл:\n{ex.Message}",
                    "Помилка імпорту",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            CardDto[]? imported;
            try
            {
                imported = JsonSerializer.Deserialize<CardDto[]>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Помилка розбору JSON:\n{ex.Message}",
                    "Помилка імпорту",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (imported is null || imported.Length == 0)
            {
                MessageBox.Show(
                    "У файлі немає карток.",
                    "Імпорт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var now = DateTime.UtcNow;
            var addedCount = 0;

            foreach (var dto in imported)
            {
                if (string.IsNullOrWhiteSpace(dto.Word) ||
                    string.IsNullOrWhiteSpace(dto.Definition))
                {
                    continue; // пропускаємо порожні
                }

                var card = new Card
                {
                    Word = dto.Word.Trim(),
                    Definition = dto.Definition.Trim(),
                    Box = 0,
                    NextShowTime = now,
                    ErrorCount = 0,
                    IsHard = false,
                    UserId = _currentUser.Id
                };

                _db.Cards.Add(card);
                addedCount++;
            }

            if (addedCount == 0)
            {
                MessageBox.Show(
                    "У файлі не знайшлось жодної коректної картки.",
                    "Імпорт",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _db.SaveChanges();
            LoadCards();

            MessageBox.Show(
                $"Імпортовано {addedCount} карток.",
                "Імпорт завершено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// Кнопка "Користувачі" — відкриває форму керування користувачами.
        /// </summary>
        private void btnUsers_Click(object sender, EventArgs e)
        {
            using var form = new UsersAdminForm(_db);
            form.ShowDialog(this);
        }
    }
}
