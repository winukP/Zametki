namespace Zametki
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvExpenses = new DataGridView();
            clnName = new DataGridViewTextBoxColumn();
            clnSumma = new DataGridViewTextBoxColumn();
            clnCateg = new DataGridViewTextBoxColumn();
            clnDate = new DataGridViewTextBoxColumn();
            ClnCheck = new DataGridViewCheckBoxColumn();
            btnAdd = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnDeleteAll = new Button();
            numericUpDown1 = new NumericUpDown();
            progressBar1 = new ProgressBar();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // dgvExpenses
            // 
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Columns.AddRange(new DataGridViewColumn[] { clnName, clnSumma, clnCateg, clnDate, ClnCheck });
            dgvExpenses.Location = new Point(12, 129);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.Size = new Size(678, 309);
            dgvExpenses.TabIndex = 0;
            // 
            // clnName
            // 
            clnName.HeaderText = "Название";
            clnName.MinimumWidth = 6;
            clnName.Name = "clnName";
            clnName.Width = 125;
            // 
            // clnSumma
            // 
            clnSumma.HeaderText = "Сумма";
            clnSumma.MinimumWidth = 6;
            clnSumma.Name = "clnSumma";
            clnSumma.Width = 125;
            // 
            // clnCateg
            // 
            clnCateg.HeaderText = "Категория";
            clnCateg.MinimumWidth = 6;
            clnCateg.Name = "clnCateg";
            clnCateg.Width = 125;
            // 
            // clnDate
            // 
            clnDate.HeaderText = "Дата";
            clnDate.MinimumWidth = 6;
            clnDate.Name = "clnDate";
            clnDate.Width = 125;
            // 
            // ClnCheck
            // 
            ClnCheck.HeaderText = "Трата";
            ClnCheck.MinimumWidth = 6;
            ClnCheck.Name = "ClnCheck";
            ClnCheck.Width = 125;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 94);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(170, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Добавить расход";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(12, 24);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(192, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить выбранный";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(188, 94);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(211, 29);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Редактировать выбранный";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDeleteAll
            // 
            btnDeleteAll.Location = new Point(12, 59);
            btnDeleteAll.Name = "btnDeleteAll";
            btnDeleteAll.Size = new Size(311, 29);
            btnDeleteAll.TabIndex = 4;
            btnDeleteAll.Text = "Очистить все траты за выбранный месяц";
            btnDeleteAll.UseVisualStyleBackColor = true;
            btnDeleteAll.Click += btnDeleteAll_Click_1;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(220, 24);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged_1;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(390, 24);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(125, 29);
            progressBar1.TabIndex = 6;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(364, 63);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(50, 20);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "label1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblStatus);
            Controls.Add(progressBar1);
            Controls.Add(numericUpDown1);
            Controls.Add(btnDeleteAll);
            Controls.Add(btnEdit);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(dgvExpenses);
            Name = "MainForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvExpenses;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnDeleteAll;
        private NumericUpDown numericUpDown1;
        private ProgressBar progressBar1;
        private Label lblStatus;
        private DataGridViewTextBoxColumn clnName;
        private DataGridViewTextBoxColumn clnSumma;
        private DataGridViewTextBoxColumn clnCateg;
        private DataGridViewTextBoxColumn clnDate;
        private DataGridViewCheckBoxColumn ClnCheck;
    }
}
