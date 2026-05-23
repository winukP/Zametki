using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;
using System.Windows.Forms;
using Serilog;
using Zametki.Classes;

namespace Zametki
{
    public partial class MainForm : Form
    {

        private BudgetData _data = new BudgetData();
        private const string JsonPath = @"..\..\..\Classes\expenses.json";

        public MainForm()
        {
            InitializeComponent();
            numericUpDown1.Maximum = 1000000;
            numericUpDown1.DecimalPlaces = 2;
            dgvExpenses.AutoGenerateColumns = false;

            clnName.DataPropertyName = "Title";
            clnSumma.DataPropertyName = "Amount";
            clnCateg.DataPropertyName = "Category";
            clnDate.DataPropertyName = "Date";
            ClnCheck.DataPropertyName = "IsRequired";

            LoadData();
        }
        private void LoadData()
        {
            try
            {
                if (File.Exists(JsonPath))
                {
                    string json = File.ReadAllText(JsonPath);
                    _data = JsonSerializer.Deserialize<BudgetData>(json) ?? new BudgetData();
                    Log.Information("Данные успешно загружены {JsonPath}", JsonPath);
                }

                numericUpDown1.Value = _data.MonthlyLimit;
                UpdateUI();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при загрузке данных из JSON");
                MessageBox.Show("Не удалось загрузить данные.");
            }
        }

        private void SaveData()
        {
            try
            {
                _data.MonthlyLimit = numericUpDown1.Value;
                string json = JsonSerializer.Serialize(_data, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(JsonPath, json);
                Log.Information("Данные автоматически сохранены в файл");
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при сохранении данных в JSON");
            }
        }

        private void UpdateUI()
        {
            DateTime currentMonth = DateTime.Today;
            dgvExpenses.DataSource = null;
            dgvExpenses.DataSource = _data.Expenses;
            decimal totalSpent = _data.Expenses
                .Where(e => e.Date.Month == currentMonth.Month && e.Date.Year == currentMonth.Year)
                .Sum(e => e.Amount);

            decimal limit = numericUpDown1.Value;
            decimal remaining = limit - totalSpent;

            lblStatus.Text = $"Остаток: {remaining} руб. Потрачено: {totalSpent} руб.";
            if (limit > 0)
            {
                int percentage = (int)((totalSpent / limit) * 100);
                progressBar1.Value = Math.Min(percentage, 100);
            }
            else
            {
                progressBar1.Value = 0;
            }
            if (totalSpent > limit)
            {
                decimal overspent = totalSpent - limit;
                lblStatus.Text += $"\nПревышение на {overspent} руб!";
                lblStatus.BackColor = System.Drawing.Color.Red;
                lblStatus.ForeColor = System.Drawing.Color.White;

                Log.Warning("Превышение бюджета на сумму {Overspent} руб.", overspent);
            }
            else
            {
                lblStatus.BackColor = System.Drawing.Color.Transparent;
                lblStatus.ForeColor = System.Drawing.Color.Black;
            }
        }
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            var form = new AddForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var newExpense = new Expense
                {
                    Title = form.ExpenseTitle,
                    Amount = form.Amount,
                    Category = form.Category,
                    Date = form.Date,
                    IsRequired = form.IsRequired
                };

                _data.Expenses.Add(newExpense);
                Log.Information("Добавлен расход: {Title}, Сумма: {Amount}", newExpense.Title, newExpense.Amount);

                SaveData();
                UpdateUI();
            }
        }
        private void btnDeleteAll_Click_1(object sender, EventArgs e)
        {
            DateTime currentMonth = DateTime.Today;

            var confirmResult = MessageBox.Show(
                $"Вы уверены, что хотите удалить все траты за текущий месяц ({currentMonth:MMMM yyyy})?",
                "Подтверждение очистки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            int removed = _data.Expenses.RemoveAll(x => x.Date.Month == currentMonth.Month && x.Date.Year == currentMonth.Year);
            Log.Information("Удалено записей: {Count}", removed);

            SaveData();
            UpdateUI();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (dgvExpenses.CurrentRow != null)
            {
                int index = dgvExpenses.CurrentRow.Index;
                if (index >= 0 && index < _data.Expenses.Count)
                {
                    var selected = _data.Expenses[index];
                    _data.Expenses.RemoveAt(index);
                    Log.Information("Удален расход: {Title}, Сумма: {Amount}", selected.Title, selected.Amount);

                    SaveData();
                    UpdateUI();
                }
            }
            else
            {
                MessageBox.Show("Выберите строку в таблице для удаления!");
            }
        }

        private void numericUpDown1_ValueChanged_1(object sender, EventArgs e)
        {
            Log.Information("Изменен лимит бюджета. Новый лимит: {Limit} руб.", numericUpDown1.Value);
            SaveData();
            UpdateUI();
        }
    }
}
