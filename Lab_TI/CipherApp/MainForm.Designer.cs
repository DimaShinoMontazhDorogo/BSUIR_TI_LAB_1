namespace CipherApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblAlgorithm = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.lblInput = new System.Windows.Forms.Label();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.lblOutput = new System.Windows.Forms.Label();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.rbEncrypt = new System.Windows.Forms.RadioButton();
            this.rbDecrypt = new System.Windows.Forms.RadioButton();
            this.txtKey1 = new System.Windows.Forms.TextBox();
            this.lblKey1 = new System.Windows.Forms.Label();
            this.txtKey2 = new System.Windows.Forms.TextBox();
            this.lblKey2 = new System.Windows.Forms.Label();
            this.btnExecute = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            
            this.lblViz1 = new System.Windows.Forms.Label();
            this.lblViz2 = new System.Windows.Forms.Label();
            this.dgvColumnar1 = new System.Windows.Forms.DataGridView();
            this.dgvColumnar2 = new System.Windows.Forms.DataGridView();
            this.dgvVigenere = new System.Windows.Forms.DataGridView();
            
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumnar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumnar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVigenere)).BeginInit();
            this.SuspendLayout();
            
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            cellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            
            // cmbAlgorithm
            this.cmbAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgorithm.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.cmbAlgorithm.FormattingEnabled = true;
            this.cmbAlgorithm.Items.AddRange(new object[] {
            "Столбцовый метод (2 ключа)",
            "Алгоритм Виженера (самогенерирующийся ключ)"});
            this.cmbAlgorithm.Location = new System.Drawing.Point(15, 45);
            this.cmbAlgorithm.Name = "cmbAlgorithm";
            this.cmbAlgorithm.Size = new System.Drawing.Size(460, 37);
            this.cmbAlgorithm.TabIndex = 0;
            this.cmbAlgorithm.SelectedIndexChanged += new System.EventHandler(this.cmbAlgorithm_SelectedIndexChanged);
            
            // lblAlgorithm
            this.lblAlgorithm.AutoSize = true;
            this.lblAlgorithm.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.lblAlgorithm.Location = new System.Drawing.Point(10, 15);
            this.lblAlgorithm.Name = "lblAlgorithm";
            this.lblAlgorithm.Size = new System.Drawing.Size(286, 29);
            this.lblAlgorithm.TabIndex = 1;
            this.lblAlgorithm.Text = "Алгоритм шифрования:";
            
            // txtInput
            this.txtInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.txtInput.Location = new System.Drawing.Point(15, 230);
            this.txtInput.Multiline = true;
            this.txtInput.Name = "txtInput";
            this.txtInput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInput.Size = new System.Drawing.Size(460, 140);
            this.txtInput.TabIndex = 2;
            this.txtInput.TextChanged += new System.EventHandler(this.Input_TextChanged);
            
            // lblInput
            this.lblInput.AutoSize = true;
            this.lblInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.lblInput.Location = new System.Drawing.Point(10, 195);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(193, 29);
            this.lblInput.TabIndex = 3;
            this.lblInput.Text = "Входной текст:";
            
            // txtOutput
            this.txtOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.txtOutput.Location = new System.Drawing.Point(500, 230);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(460, 140);
            this.txtOutput.TabIndex = 4;
            
            // lblOutput
            this.lblOutput.AutoSize = true;
            this.lblOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.lblOutput.Location = new System.Drawing.Point(495, 195);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(138, 29);
            this.lblOutput.TabIndex = 5;
            this.lblOutput.Text = "Результат:";
            
            // btnLoad
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnLoad.Location = new System.Drawing.Point(15, 385);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(240, 45);
            this.btnLoad.TabIndex = 6;
            this.btnLoad.Text = "Загрузить из файла";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            
            // btnSave
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnSave.Location = new System.Drawing.Point(500, 385);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(240, 45);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Сохранить в файл";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            
            // rbEncrypt
            this.rbEncrypt.AutoSize = true;
            this.rbEncrypt.Checked = true;
            this.rbEncrypt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.rbEncrypt.Location = new System.Drawing.Point(500, 45);
            this.rbEncrypt.Name = "rbEncrypt";
            this.rbEncrypt.Size = new System.Drawing.Size(193, 33);
            this.rbEncrypt.TabIndex = 8;
            this.rbEncrypt.TabStop = true;
            this.rbEncrypt.Text = "Зашифровать";
            this.rbEncrypt.UseVisualStyleBackColor = true;
            this.rbEncrypt.CheckedChanged += new System.EventHandler(this.Mode_CheckedChanged);
            
            // rbDecrypt
            this.rbDecrypt.AutoSize = true;
            this.rbDecrypt.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.rbDecrypt.Location = new System.Drawing.Point(730, 45);
            this.rbDecrypt.Name = "rbDecrypt";
            this.rbDecrypt.Size = new System.Drawing.Size(203, 33);
            this.rbDecrypt.TabIndex = 9;
            this.rbDecrypt.Text = "Расшифровать";
            this.rbDecrypt.UseVisualStyleBackColor = true;
            this.rbDecrypt.CheckedChanged += new System.EventHandler(this.Mode_CheckedChanged);
            
            // txtKey1
            this.txtKey1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.txtKey1.Location = new System.Drawing.Point(15, 135);
            this.txtKey1.Name = "txtKey1";
            this.txtKey1.Size = new System.Drawing.Size(220, 34);
            this.txtKey1.TabIndex = 10;
            this.txtKey1.TextChanged += new System.EventHandler(this.Input_TextChanged);
            
            // lblKey1
            this.lblKey1.AutoSize = true;
            this.lblKey1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.lblKey1.Location = new System.Drawing.Point(10, 100);
            this.lblKey1.Name = "lblKey1";
            this.lblKey1.Size = new System.Drawing.Size(100, 29);
            this.lblKey1.TabIndex = 11;
            this.lblKey1.Text = "Ключ 1:";
            
            // txtKey2
            this.txtKey2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.txtKey2.Location = new System.Drawing.Point(255, 135);
            this.txtKey2.Name = "txtKey2";
            this.txtKey2.Size = new System.Drawing.Size(220, 34);
            this.txtKey2.TabIndex = 12;
            this.txtKey2.TextChanged += new System.EventHandler(this.Input_TextChanged);
            
            // lblKey2
            this.lblKey2.AutoSize = true;
            this.lblKey2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.lblKey2.Location = new System.Drawing.Point(250, 100);
            this.lblKey2.Name = "lblKey2";
            this.lblKey2.Size = new System.Drawing.Size(100, 29);
            this.lblKey2.TabIndex = 13;
            this.lblKey2.Text = "Ключ 2:";
            
            // btnExecute
            this.btnExecute.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnExecute.Location = new System.Drawing.Point(500, 130);
            this.btnExecute.Name = "btnExecute";
            this.btnExecute.Size = new System.Drawing.Size(200, 45);
            this.btnExecute.TabIndex = 14;
            this.btnExecute.Text = "Выполнить";
            this.btnExecute.UseVisualStyleBackColor = true;
            this.btnExecute.Click += new System.EventHandler(this.btnExecute_Click);
            
            // btnClear
            this.btnClear.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F);
            this.btnClear.Location = new System.Drawing.Point(730, 130);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(200, 45);
            this.btnClear.TabIndex = 15;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            
            // lblViz1
            this.lblViz1.AutoSize = true;
            this.lblViz1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblViz1.Location = new System.Drawing.Point(10, 445);
            this.lblViz1.Name = "lblViz1";
            this.lblViz1.Size = new System.Drawing.Size(104, 29);
            this.lblViz1.TabIndex = 16;
            this.lblViz1.Text = "Этап 1:";
            this.lblViz1.Visible = false;

            // lblViz2
            this.lblViz2.AutoSize = true;
            this.lblViz2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblViz2.Location = new System.Drawing.Point(495, 445);
            this.lblViz2.Name = "lblViz2";
            this.lblViz2.Size = new System.Drawing.Size(104, 29);
            this.lblViz2.TabIndex = 17;
            this.lblViz2.Text = "Этап 2:";
            this.lblViz2.Visible = false;

            // dgvColumnar1
            this.dgvColumnar1.ColumnHeadersVisible = false;
            this.dgvColumnar1.RowHeadersVisible = false;
            this.dgvColumnar1.AllowUserToAddRows = false;
            this.dgvColumnar1.AllowUserToDeleteRows = false;
            this.dgvColumnar1.ReadOnly = true;
            this.dgvColumnar1.DefaultCellStyle = cellStyle;
            this.dgvColumnar1.Location = new System.Drawing.Point(15, 480);
            this.dgvColumnar1.Name = "dgvColumnar1";
            this.dgvColumnar1.Size = new System.Drawing.Size(460, 320);
            this.dgvColumnar1.TabIndex = 18;
            this.dgvColumnar1.Visible = false;
            this.dgvColumnar1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;

            // dgvColumnar2
            this.dgvColumnar2.ColumnHeadersVisible = false;
            this.dgvColumnar2.RowHeadersVisible = false;
            this.dgvColumnar2.AllowUserToAddRows = false;
            this.dgvColumnar2.AllowUserToDeleteRows = false;
            this.dgvColumnar2.ReadOnly = true;
            this.dgvColumnar2.DefaultCellStyle = cellStyle;
            this.dgvColumnar2.Location = new System.Drawing.Point(500, 480);
            this.dgvColumnar2.Name = "dgvColumnar2";
            this.dgvColumnar2.Size = new System.Drawing.Size(460, 320);
            this.dgvColumnar2.TabIndex = 19;
            this.dgvColumnar2.Visible = false;
            this.dgvColumnar2.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;

            // dgvVigenere
            this.dgvVigenere.ColumnHeadersVisible = false;
            this.dgvVigenere.RowHeadersVisible = true;
            this.dgvVigenere.RowHeadersWidth = 100;
            this.dgvVigenere.AllowUserToAddRows = false;
            this.dgvVigenere.AllowUserToDeleteRows = false;
            this.dgvVigenere.ReadOnly = true;
            this.dgvVigenere.DefaultCellStyle = cellStyle;
            this.dgvVigenere.Location = new System.Drawing.Point(15, 480);
            this.dgvVigenere.Name = "dgvVigenere";
            this.dgvVigenere.Size = new System.Drawing.Size(945, 320);
            this.dgvVigenere.TabIndex = 20;
            this.dgvVigenere.Visible = false;
            this.dgvVigenere.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 820);
            this.Controls.Add(this.dgvVigenere);
            this.Controls.Add(this.dgvColumnar2);
            this.Controls.Add(this.dgvColumnar1);
            this.Controls.Add(this.lblViz2);
            this.Controls.Add(this.lblViz1);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExecute);
            this.Controls.Add(this.lblKey2);
            this.Controls.Add(this.txtKey2);
            this.Controls.Add(this.lblKey1);
            this.Controls.Add(this.txtKey1);
            this.Controls.Add(this.rbDecrypt);
            this.Controls.Add(this.rbEncrypt);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.lblOutput);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.lblInput);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblAlgorithm);
            this.Controls.Add(this.cmbAlgorithm);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Name = "MainForm";
            this.Text = "Шифрование (Вариант 10)";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumnar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvColumnar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVigenere)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbAlgorithm;
        private System.Windows.Forms.Label lblAlgorithm;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.RadioButton rbEncrypt;
        private System.Windows.Forms.RadioButton rbDecrypt;
        private System.Windows.Forms.TextBox txtKey1;
        private System.Windows.Forms.Label lblKey1;
        private System.Windows.Forms.TextBox txtKey2;
        private System.Windows.Forms.Label lblKey2;
        private System.Windows.Forms.Button btnExecute;
        private System.Windows.Forms.Button btnClear;
        
        private System.Windows.Forms.Label lblViz1;
        private System.Windows.Forms.Label lblViz2;
        private System.Windows.Forms.DataGridView dgvColumnar1;
        private System.Windows.Forms.DataGridView dgvColumnar2;
        private System.Windows.Forms.DataGridView dgvVigenere;
    }
}
