using System;
using System.Windows.Forms;

namespace FlashCardMemory.WinForms
{
    public partial class TrainingOptionsForm : Form
    {
        public TrainingMode SelectedMode { get; private set; } = TrainingMode.All;

        /// <summary>
        /// Коефіцієнт інтервалів:
        /// 1.00 - нормальна швидкість (інтервали як у ТЗ)
        /// 0.50 - удвічі швидше
        /// 0.10 - у 10 разів швидше
        /// </summary>
        public double IntervalFactor { get; private set; } = 1.0;

        private readonly double _initialIntervalFactor;

        /// <summary>
        /// Робочий конструктор: приймає початковий коефіцієнт,
        /// який буде показаний у NumericUpDown.
        /// </summary>
        public TrainingOptionsForm(double initialIntervalFactor)
        {
            if (initialIntervalFactor <= 0)
            {
                initialIntervalFactor = 1.0;
            }

            _initialIntervalFactor = initialIntervalFactor;

            InitializeComponent();

            // Заповнюємо режими
            cmbMode.Items.Add("Усі картки");
            cmbMode.Items.Add("Картки з помилками");
            cmbMode.Items.Add("Важкі картки");
            cmbMode.Items.Add("Нові картки");
            cmbMode.SelectedIndex = 0;

            // Налаштовуємо NumericUpDown для коефіцієнта
            nudIntervalFactor.Minimum = 0.01M;
            nudIntervalFactor.Maximum = 1.00M;
            nudIntervalFactor.DecimalPlaces = 2;
            nudIntervalFactor.Increment = 0.01M;

            // Встановлюємо стартове значення з _initialIntervalFactor,
            // обмежуючи діапазоном [Min, Max]
            decimal initial = (decimal)_initialIntervalFactor;
            if (initial < nudIntervalFactor.Minimum) initial = nudIntervalFactor.Minimum;
            if (initial > nudIntervalFactor.Maximum) initial = nudIntervalFactor.Maximum;

            nudIntervalFactor.Value = initial;
        }

        /// <summary>
        /// Порожній конструктор — для дизайнера.
        /// У коді краще використовувати конструктор з параметром.
        /// </summary>
        public TrainingOptionsForm() : this(1.0)
        {
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            // Зчитуємо коефіцієнт
            double factor = (double)nudIntervalFactor.Value;
            if (factor <= 0)
            {
                factor = 1.0;
            }
            IntervalFactor = factor;

            // Мапимо вибраний режим
            switch (cmbMode.SelectedIndex)
            {
                case 1:
                    SelectedMode = TrainingMode.ErrorsOnly;
                    break;
                case 2:
                    SelectedMode = TrainingMode.HardOnly;
                    break;
                case 3:
                    SelectedMode = TrainingMode.NewOnly;
                    break;
                case 0:
                default:
                    SelectedMode = TrainingMode.All;
                    break;
            }

            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
