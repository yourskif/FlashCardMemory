using System;
using System.Linq;
using System.Windows.Forms;
using Domain.Entities;
using Domain.Interfaces;
using Domain.Services;
using FlashCardMemory.Persistence.Data;

namespace FlashCardMemory.WinForms
{
    public partial class TrainingForm : Form
    {
        private readonly FlashcardsDbContext _db;
        private readonly User _currentUser;
        private readonly ITrainingService _trainingService;
        private readonly TrainingMode _mode;
        private readonly bool _hasCards;
        private readonly double _intervalFactor;   // коефіцієнт інтервалів

        private Card? _currentCard;

        public TrainingForm(
            FlashcardsDbContext db,
            User currentUser,
            TrainingMode mode,
            double intervalFactor = 1.0)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _mode = mode;

            if (intervalFactor <= 0)
            {
                intervalFactor = 1.0;
            }

            _intervalFactor = intervalFactor;

            InitializeComponent();

            Text = $"Тренування — {_currentUser.Name} ({_mode})";

            // Базовий запит: усі картки поточного користувача
            var baseQuery = _db.Cards.Where(c => c.UserId == _currentUser.Id);

            // Чи є хоч одна картка у користувача взагалі (без урахування режиму)
            var hasAnyCardsForUser = baseQuery.Any();

            // Застосовуємо фільтр по режиму
            var query = baseQuery;

            switch (_mode)
            {
                case TrainingMode.ErrorsOnly:
                    query = query.Where(c => c.ErrorCount > 0 && !c.IsHard);
                    break;

                case TrainingMode.HardOnly:
                    query = query.Where(c => c.IsHard);
                    break;

                case TrainingMode.NewOnly:
                    query = query.Where(c => c.Box == 0 && c.ErrorCount == 0 && !c.IsHard);
                    break;

                case TrainingMode.All:
                default:
                    break;
            }

            var cards = query.OrderBy(c => c.Id).ToList();
            _hasCards = cards.Count > 0;

            _trainingService = new TrainingService(cards, _intervalFactor);

            if (!hasAnyCardsForUser)
            {
                // У користувача взагалі немає жодної картки
                lblWord.Text = "У Вас ще немає жодної картки.\nСтворіть картки в режимі адміністратора і спробуйте знову.";
                lblDefinition.Text = string.Empty;

                btnShowAnswer.Enabled = false;
                btnKnow.Enabled = false;
                btnDontKnow.Enabled = false;
                btnClose.Enabled = true;
            }
            else if (!_hasCards)
            {
                // Картки є, але не підходять під вибраний режим
                lblWord.Text = "Немає карток для вибраного режиму.\nОберіть інший режим або додайте нові слова.";
                lblDefinition.Text = string.Empty;

                btnShowAnswer.Enabled = false;
                btnKnow.Enabled = false;
                btnDontKnow.Enabled = false;
                btnClose.Enabled = true;
            }
            else
            {
                // Є картки для тренування у цьому режимі
                btnShowAnswer.Enabled = true;
                btnKnow.Enabled = true;        // завжди можна відповісти
                btnDontKnow.Enabled = true;    // навіть не показуючи визначення
                btnClose.Enabled = true;
            }
        }

        private void TrainingForm_Load(object sender, EventArgs e)
        {
            if (_hasCards)
            {
                LoadNextCard();
            }
        }

        private void LoadNextCard()
        {
            var now = DateTime.UtcNow;
            _currentCard = _trainingService.GetNextCard(now);

            if (_currentCard is null)
            {
                string message;

                if (_trainingService.AllCardsFinished())
                {
                    // Фінальний стан: усі слова вивчені
                    message =
                        "Усі слова в цьому режимі вже вивчені.\n" +
                        "Можна закрити вікно або обрати інший режим.";
                }
                else
                {
                    // Тимчасовий стан: немає слів на даний момент, але будуть пізніше
                    message =
                        "Ви тимчасово завершили тренування.\n" +
                        "Поверніться пізніше, щоб продовжити.";
                }

                lblWord.Text = message;
                lblDefinition.Text = string.Empty;

                btnShowAnswer.Enabled = false;
                btnKnow.Enabled = false;
                btnDontKnow.Enabled = false;

                return;
            }

            // Є поточна картка — показуємо слово, ховаємо визначення
            lblWord.Text = _currentCard.Word;
            lblDefinition.Text = "???";

            // У цьому стані користувач вже може натиснути
            // "Я запам'ятав" або "Я не запам'ятав" без показу визначення.
            btnShowAnswer.Enabled = true;
            btnKnow.Enabled = true;
            btnDontKnow.Enabled = true;
        }

        private void btnShowAnswer_Click(object sender, EventArgs e)
        {
            if (_currentCard is null)
            {
                return;
            }

            // Просто показуємо визначення, НЕ чіпаємо стан кнопок
            lblDefinition.Text = _currentCard.Definition;
        }

        private void btnKnow_Click(object sender, EventArgs e)
        {
            ProcessAnswer(isCorrect: true);
        }

        private void btnDontKnow_Click(object sender, EventArgs e)
        {
            ProcessAnswer(isCorrect: false);
        }

        private void ProcessAnswer(bool isCorrect)
        {
            if (_currentCard is null)
            {
                return;
            }

            var now = DateTime.UtcNow;

            _trainingService.ProcessAnswer(_currentCard, isCorrect, now);

            _db.Cards.Update(_currentCard);
            _db.SaveChanges();

            if (_trainingService.AllCardsFinished())
            {
                const string finishedMessage =
                    "Усі слова в цьому режимі вже вивчені.\n" +
                    "Можна закрити вікно або обрати інший режим.";

                lblWord.Text = finishedMessage;
                lblDefinition.Text = string.Empty;

                btnShowAnswer.Enabled = false;
                btnKnow.Enabled = false;
                btnDontKnow.Enabled = false;

                return;
            }

            LoadNextCard();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
