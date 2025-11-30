using System;
using System.Windows.Forms;
using Domain.Entities;

namespace FlashCardMemory.WinForms
{
    public partial class CardForm : Form
    {
        // Публічні властивості – те, що ввів користувач
        public string Word
        {
            get => txtWord.Text.Trim();
            set => txtWord.Text = value;
        }

        public string Definition
        {
            get => txtDefinition.Text.Trim();
            set => txtDefinition.Text = value;
        }

        // Створення нової картки
        public CardForm()
        {
            InitializeComponent();
        }

        // Редагування існуючої картки
        public CardForm(Card card) : this()
        {
            if (card == null) throw new ArgumentNullException(nameof(card));

            Word = card.Word;
            Definition = card.Definition;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Word) || string.IsNullOrWhiteSpace(Definition))
            {
                MessageBox.Show(
                    "Заповніть і слово, і переклад.",
                    "Некоректні дані",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
