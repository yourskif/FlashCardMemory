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
        private bool _isAnswerShown;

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

            // Більше НЕ показуємо factor у заголовку
            Text = $"Тренування — {_currentUser.Name} ({_mode})";

            // Базовий запит: картки поточного користувача
            var query = _db.Cards.Where(c => c.UserId == _currentUser.Id);

            // Фільтр по режиму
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

            // Передаємо коефіцієнт у доменний сервіс
            _trainingService = new TrainingService(cards, _intervalFactor);

            if (!_hasCards)
            {
                lblWord.Text = "Немає карток для вибраного режиму.";
                lblDefinition.Text = string.Empty;

                btnShowAnswer.Enabled = false;
                btnKnow.Enabled = false;
                btnDontKnow.Enabled = false;
            }
            else
            {
                btnShowAnswer.Enabled = true;
                btnKnow.Enabled = true;
                btnDontKnow.Enabled = true;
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
            _isAnswerShown = false;

            if (_currentCard is null)
            {
                lblWord.Text = "Картки на зараз закінчилися.";
                lblDefinition.Text = string.Empty;

                btnShowAnswer.Enabled = false;
                btnKnow.Enabled = false;
                btnDontKnow.Enabled = false;

                return;
            }

            lblWord.Text = _currentCard.Word;
            lblDefinition.Text = "???";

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

            lblDefinition.Text = _currentCard.Definition;
            _isAnswerShown = true;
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
                lblWord.Text = "Тренування завершено.";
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
