namespace Lab4
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbAddSequence = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblFirstTerm = new System.Windows.Forms.Label();
            this.txtFirstTerm = new System.Windows.Forms.TextBox();
            this.cmbSequenceType = new System.Windows.Forms.ComboBox();
            this.lblType = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtDifference = new System.Windows.Forms.TextBox();
            this.lblDifference = new System.Windows.Forms.Label();
            this.txtRatio = new System.Windows.Forms.TextBox();
            this.lblRatio = new System.Windows.Forms.Label();
            this.gbSequences = new System.Windows.Forms.GroupBox();
            this.lstSequences = new System.Windows.Forms.ListBox();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnShowInfo = new System.Windows.Forms.Button();
            this.numTerms = new System.Windows.Forms.NumericUpDown();
            this.lblTerms = new System.Windows.Forms.Label();
            this.btnCalculateSums = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnSort = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.gbAddSequence.SuspendLayout();
            this.gbSequences.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTerms)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(12, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(354, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Робота з числовими послідовностями";
            // 
            // gbAddSequence
            // 
            this.gbAddSequence.Controls.Add(this.txtRatio);
            this.gbAddSequence.Controls.Add(this.lblRatio);
            this.gbAddSequence.Controls.Add(this.txtDifference);
            this.gbAddSequence.Controls.Add(this.lblDifference);
            this.gbAddSequence.Controls.Add(this.btnAdd);
            this.gbAddSequence.Controls.Add(this.lblType);
            this.gbAddSequence.Controls.Add(this.cmbSequenceType);
            this.gbAddSequence.Controls.Add(this.txtFirstTerm);
            this.gbAddSequence.Controls.Add(this.lblFirstTerm);
            this.gbAddSequence.Controls.Add(this.txtName);
            this.gbAddSequence.Controls.Add(this.lblName);
            this.gbAddSequence.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gbAddSequence.Location = new System.Drawing.Point(16, 78);
            this.gbAddSequence.Name = "gbAddSequence";
            this.gbAddSequence.Size = new System.Drawing.Size(810, 228);
            this.gbAddSequence.TabIndex = 1;
            this.gbAddSequence.TabStop = false;
            this.gbAddSequence.Text = "Додати нову послідовність";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblName.Location = new System.Drawing.Point(42, 48);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(69, 24);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Назва:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(117, 43);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(199, 29);
            this.txtName.TabIndex = 3;
            // 
            // lblFirstTerm
            // 
            this.lblFirstTerm.AutoSize = true;
            this.lblFirstTerm.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblFirstTerm.Location = new System.Drawing.Point(9, 170);
            this.lblFirstTerm.Name = "lblFirstTerm";
            this.lblFirstTerm.Size = new System.Drawing.Size(133, 24);
            this.lblFirstTerm.TabIndex = 4;
            this.lblFirstTerm.Text = "Перший член:";
            // 
            // txtFirstTerm
            // 
            this.txtFirstTerm.Location = new System.Drawing.Point(168, 165);
            this.txtFirstTerm.Name = "txtFirstTerm";
            this.txtFirstTerm.Size = new System.Drawing.Size(159, 29);
            this.txtFirstTerm.TabIndex = 5;
            this.txtFirstTerm.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumeric_KeyPress);
            // 
            // cmbSequenceType
            // 
            this.cmbSequenceType.FormattingEnabled = true;
            this.cmbSequenceType.Items.AddRange(new object[] {
            "Арифметична послідовність",
            "Геометрична послідовність",
            "Числа Фібоначчі"});
            this.cmbSequenceType.Location = new System.Drawing.Point(117, 94);
            this.cmbSequenceType.Name = "cmbSequenceType";
            this.cmbSequenceType.Size = new System.Drawing.Size(317, 32);
            this.cmbSequenceType.TabIndex = 6;
            this.cmbSequenceType.SelectedIndexChanged += new System.EventHandler(this.cmbSequenceType_SelectedIndexChanged);
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblType.Location = new System.Drawing.Point(42, 102);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(49, 24);
            this.lblType.TabIndex = 7;
            this.lblType.Text = "Тип:";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(548, 149);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(132, 45);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Додати";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtDifference
            // 
            this.txtDifference.Location = new System.Drawing.Point(548, 43);
            this.txtDifference.Name = "txtDifference";
            this.txtDifference.Size = new System.Drawing.Size(159, 29);
            this.txtDifference.TabIndex = 10;
            this.txtDifference.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumeric_KeyPress);
            // 
            // lblDifference
            // 
            this.lblDifference.AutoSize = true;
            this.lblDifference.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDifference.Location = new System.Drawing.Point(430, 48);
            this.lblDifference.Name = "lblDifference";
            this.lblDifference.Size = new System.Drawing.Size(112, 24);
            this.lblDifference.TabIndex = 9;
            this.lblDifference.Text = "Різниця (d):";
            // 
            // txtRatio
            // 
            this.txtRatio.Location = new System.Drawing.Point(548, 43);
            this.txtRatio.Name = "txtRatio";
            this.txtRatio.Size = new System.Drawing.Size(159, 29);
            this.txtRatio.TabIndex = 12;
            this.txtRatio.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumeric_KeyPress);
            // 
            // lblRatio
            // 
            this.lblRatio.AutoSize = true;
            this.lblRatio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblRatio.Location = new System.Drawing.Point(399, 48);
            this.lblRatio.Name = "lblRatio";
            this.lblRatio.Size = new System.Drawing.Size(143, 24);
            this.lblRatio.TabIndex = 11;
            this.lblRatio.Text = "Знаменник (q):";
            // 
            // gbSequences
            // 
            this.gbSequences.Controls.Add(this.btnClearAll);
            this.gbSequences.Controls.Add(this.btnSave);
            this.gbSequences.Controls.Add(this.lblStats);
            this.gbSequences.Controls.Add(this.btnSort);
            this.gbSequences.Controls.Add(this.lblCount);
            this.gbSequences.Controls.Add(this.btnCalculateSums);
            this.gbSequences.Controls.Add(this.lblTerms);
            this.gbSequences.Controls.Add(this.numTerms);
            this.gbSequences.Controls.Add(this.btnShowInfo);
            this.gbSequences.Controls.Add(this.btnRemove);
            this.gbSequences.Controls.Add(this.lstSequences);
            this.gbSequences.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.gbSequences.Location = new System.Drawing.Point(16, 323);
            this.gbSequences.Name = "gbSequences";
            this.gbSequences.Size = new System.Drawing.Size(810, 399);
            this.gbSequences.TabIndex = 2;
            this.gbSequences.TabStop = false;
            this.gbSequences.Text = "Список послідовностей";
            // 
            // lstSequences
            // 
            this.lstSequences.FormattingEnabled = true;
            this.lstSequences.ItemHeight = 24;
            this.lstSequences.Location = new System.Drawing.Point(6, 125);
            this.lstSequences.Name = "lstSequences";
            this.lstSequences.Size = new System.Drawing.Size(207, 268);
            this.lstSequences.TabIndex = 0;
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(591, 278);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(213, 45);
            this.btnRemove.TabIndex = 13;
            this.btnRemove.Text = "Видалити";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnShowInfo
            // 
            this.btnShowInfo.Location = new System.Drawing.Point(591, 227);
            this.btnShowInfo.Name = "btnShowInfo";
            this.btnShowInfo.Size = new System.Drawing.Size(213, 45);
            this.btnShowInfo.TabIndex = 14;
            this.btnShowInfo.Text = "Детальна інформація";
            this.btnShowInfo.UseVisualStyleBackColor = true;
            this.btnShowInfo.Click += new System.EventHandler(this.btnShowInfo_Click);
            // 
            // numTerms
            // 
            this.numTerms.Location = new System.Drawing.Point(325, 40);
            this.numTerms.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTerms.Name = "numTerms";
            this.numTerms.Size = new System.Drawing.Size(120, 29);
            this.numTerms.TabIndex = 15;
            this.numTerms.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblTerms
            // 
            this.lblTerms.AutoSize = true;
            this.lblTerms.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTerms.Location = new System.Drawing.Point(2, 45);
            this.lblTerms.Name = "lblTerms";
            this.lblTerms.Size = new System.Drawing.Size(306, 24);
            this.lblTerms.TabIndex = 13;
            this.lblTerms.Text = "Кількість членів для обчислення:";
            // 
            // btnCalculateSums
            // 
            this.btnCalculateSums.Location = new System.Drawing.Point(483, 24);
            this.btnCalculateSums.Name = "btnCalculateSums";
            this.btnCalculateSums.Size = new System.Drawing.Size(213, 45);
            this.btnCalculateSums.TabIndex = 16;
            this.btnCalculateSums.Text = "Обчислити суми";
            this.btnCalculateSums.UseVisualStyleBackColor = true;
            this.btnCalculateSums.Click += new System.EventHandler(this.btnCalculateSums_Click);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblCount.Location = new System.Drawing.Point(2, 98);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(260, 24);
            this.lblCount.TabIndex = 17;
            this.lblCount.Text = "Кількість послідовностей: 0";
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(591, 176);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(213, 45);
            this.btnSort.TabIndex = 18;
            this.btnSort.Text = "Сортувати за назвою";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // lblStats
            // 
            this.lblStats.AutoSize = true;
            this.lblStats.Location = new System.Drawing.Point(283, 98);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(0, 24);
            this.lblStats.TabIndex = 19;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(591, 125);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(213, 45);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "Зберегти дані";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.Location = new System.Drawing.Point(591, 329);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(213, 45);
            this.btnClearAll.TabIndex = 21;
            this.btnClearAll.Text = "Видалити все";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(838, 761);
            this.Controls.Add(this.gbSequences);
            this.Controls.Add(this.gbAddSequence);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sequences Application";
            this.gbAddSequence.ResumeLayout(false);
            this.gbAddSequence.PerformLayout();
            this.gbSequences.ResumeLayout(false);
            this.gbSequences.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTerms)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbAddSequence;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtFirstTerm;
        private System.Windows.Forms.Label lblFirstTerm;
        private System.Windows.Forms.ComboBox cmbSequenceType;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.TextBox txtDifference;
        private System.Windows.Forms.Label lblDifference;
        private System.Windows.Forms.TextBox txtRatio;
        private System.Windows.Forms.Label lblRatio;
        private System.Windows.Forms.GroupBox gbSequences;
        private System.Windows.Forms.ListBox lstSequences;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnShowInfo;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnCalculateSums;
        private System.Windows.Forms.Label lblTerms;
        private System.Windows.Forms.NumericUpDown numTerms;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClearAll;
    }
}

