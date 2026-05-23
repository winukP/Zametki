using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zametki
{
    public partial class AddForm : Form
    {
        public string ExpenseTitle => txtTitle.Text.Trim();
        public decimal Amount => numAmount.Value;
        public string Category => cmbCategory.SelectedItem?.ToString() ?? "Остальное";
        public DateTime Date => dtpDate.Value;
        public bool IsRequired => chkRequired.Checked;

        public AddForm(string title = "", decimal amount = 0, string category = "Еда", DateTime? date = null, bool isRequired = false)
        {
            InitializeComponent();
            cmbCategory.Items.AddRange(new string[] { "Еда", "Транспорт", "Развлечения", "Здоровье", "Остальное" });
            numAmount.Minimum = 0;
            numAmount.Maximum = 1000000;
            numAmount.DecimalPlaces = 2;
            numAmount.Increment = 0.01M;
            txtTitle.Text = title;
            numAmount.Value = amount;
            cmbCategory.SelectedItem = category;
            dtpDate.Value = date ?? DateTime.Today;
            chkRequired.Checked = isRequired;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Название траты не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numAmount.Value <= 0)
            {
                MessageBox.Show("Сумма должна быть больше 0!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
