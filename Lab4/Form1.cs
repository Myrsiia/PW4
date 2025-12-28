using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4
{
    public partial class Form1 : Form
    {
        private SequenceContainer container;

        public Form1()
        {
            InitializeComponent();
            container = new SequenceContainer();
            InitializeComboBox();
            UpdateListBox();
            UpdateInputFields();

        }

        private void InitializeComboBox()
        {
            cmbSequenceType.SelectedIndex = 0;
        }

  
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введіть назву послідовності", "Попередження",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                string selectedType = cmbSequenceType.Text;
                Sequence newSequence = null;

                switch (selectedType)
                {
                    case "Арифметична послідовність":
                        if (!double.TryParse(txtFirstTerm.Text, out double firstTermA))
                            throw new FormatException("Невірний формат першого члена");
                        if (!double.TryParse(txtDifference.Text, out double difference))
                            throw new FormatException("Невірний формат різниці");

                        newSequence = new ArithmeticSequence(name, firstTermA, difference);
                        break;

                    case "Геометрична послідовність":
                        if (!double.TryParse(txtFirstTerm.Text, out double firstTermG))
                            throw new FormatException("Невірний формат першого члена");
                        if (!double.TryParse(txtRatio.Text, out double ratio))
                            throw new FormatException("Невірний формат знаменника");

                        newSequence = new GeometricSequence(name, firstTermG, ratio);
                        break;

                    case "Числа Фібоначчі":
                        newSequence = new FibonacciSequence(name);
                        break;

                    default:
                        MessageBox.Show("Оберіть тип послідовності", "Попередження",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                }

                container.Add(newSequence);
                UpdateListBox();
                ClearInputFields();
                cmbSequenceType.Focus();
            }
            catch (FormatException ex)
            {
                MessageBox.Show($"Помилка введення: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbSequenceType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateInputFields();
        }

        private void UpdateInputFields()
        {
            string selectedType = cmbSequenceType.Text;

            lblFirstTerm.Visible = false;
            txtFirstTerm.Visible = false;
            lblDifference.Visible = false;
            txtDifference.Visible = false;
            lblRatio.Visible = false;
            txtRatio.Visible = false;

            switch (selectedType)
            {
                case "Арифметична послідовність":
                    lblFirstTerm.Visible = true;
                    txtFirstTerm.Visible = true;
                    lblDifference.Visible = true;
                    txtDifference.Visible = true;
                    lblFirstTerm.Text = "Перший член (a1):";
                    break;

                case "Геометрична послідовність":
                    lblFirstTerm.Visible = true;
                    txtFirstTerm.Visible = true;
                    lblRatio.Visible = true;
                    txtRatio.Visible = true;
                    lblFirstTerm.Text = "Перший член (b1):";
                    break;

                case "Числа Фібоначчі":
                    break;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstSequences.SelectedIndex >= 0)
            {
                var result = MessageBox.Show("Видалити обрану послідовність?",
                    "Підтвердження видалення",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    container.Remove(lstSequences.SelectedIndex);
                    UpdateListBox();
                }
            }
            else
            {
                MessageBox.Show("Виберіть послідовність для видалення", "Попередження",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            if (lstSequences.SelectedIndex >= 0)
            {
                Sequence seq = container.Sequences[lstSequences.SelectedIndex];

                string info = $"{seq.GetInfo()}\n\n";
                info += $"Перші 15 членів:\n{seq.GetFirstNElements(15)}\n\n";
                info += $"Сума перших 10 членів: {seq.GetSum(10):F2}\n";
                info += $"Сума перших 20 членів: {seq.GetSum(20):F2}\n";
                info += $"20-й член послідовності: {seq.GetElement(20):F2}";

                MessageBox.Show(info, "Детальна інформація",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Виберіть послідовність для перегляду інформації",
                    "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCalculateSums_Click(object sender, EventArgs e)
        {
            try
            {
                int n = (int)numTerms.Value;
                string result = container.CalculateAllSums(n);

                MessageBox.Show(result, "Результати обчислень",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка обчислення: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateListBox()
        {
            lstSequences.Items.Clear();
            foreach (var seq in container.Sequences)
            {
                lstSequences.Items.Add($"{seq.Name} - {seq.GetType().Name.Replace("Sequence", "")}");
            }

            lblCount.Text = $"Кількість послідовностей: {container.Sequences.Count}";

            int arithmeticCount = 0;
            int geometricCount = 0;
            int fibonacciCount = 0;

            foreach (var seq in container.Sequences)
            {
                if (seq is ArithmeticSequence) arithmeticCount++;
                else if (seq is GeometricSequence) geometricCount++;
                else if (seq is FibonacciSequence) fibonacciCount++;
            }
                lblStats.Text = $"Арифметичних: {arithmeticCount}, Геометричних: {geometricCount}, Фібоначчі: {fibonacciCount}";
            
        }

        private void ClearInputFields()
        {
            txtName.Clear();
            txtFirstTerm.Clear();
            txtDifference.Clear();
            txtRatio.Clear();
            cmbSequenceType.SelectedIndex = 0;
            txtName.Focus();
        }

        private void txtNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox textBox = (TextBox)sender;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '.' && textBox.Text.IndexOf('.') > -1)
            {
                e.Handled = true;
                return;
            }

            if (e.KeyChar == '-' && textBox.SelectionStart != 0)
            {
                e.Handled = true;
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Текстовий файл (*.txt)|*.txt";
                saveDialog.Title = "Зберегти статистику";
                saveDialog.FileName = $"sequences_statistics_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    container.SaveStatisticsToFile(saveDialog.FileName);
                    MessageBox.Show($"Статистику збережено",
                        "Збереження завершено", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка збереження: {ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (container.Sequences.Count > 0)
            {
                var result = MessageBox.Show("Видалити всі послідовності?",
                    "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    container.Sequences.Clear();
                    UpdateListBox();
                }
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            container.SortByName(); 
            UpdateListBox();
            MessageBox.Show(
                "Послідовності відсортовано за назвою",
                "Сортування",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
