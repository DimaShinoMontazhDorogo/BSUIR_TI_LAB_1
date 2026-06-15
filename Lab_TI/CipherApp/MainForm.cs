using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CipherApp.Algorithms;

namespace CipherApp
{
    public partial class MainForm : Form
    {
        private const int MaxVisualizationLength = 100;

        public MainForm()
        {
            InitializeComponent();
            cmbAlgorithm.SelectedIndex = 0;
            UpdateUI();
            ClearVisualizations();
        }

        private void cmbAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateUI();
            txtOutput.Clear();
            ClearVisualizations();
        }

        private void Mode_CheckedChanged(object sender, EventArgs e)
        {
            txtOutput.Clear();
            ClearVisualizations();
        }

        private void Input_TextChanged(object sender, EventArgs e)
        {
            txtOutput.Clear();
            UpdateUI();
            ClearVisualizations();
        }

        private void UpdateUI()
        {
            bool isDoubleColumnar = cmbAlgorithm.SelectedIndex == 0;
            txtKey2.Enabled = isDoubleColumnar;
            
            bool hasText = !string.IsNullOrWhiteSpace(txtInput.Text);
            bool hasKey1 = !string.IsNullOrWhiteSpace(txtKey1.Text);
            bool hasKey2 = !string.IsNullOrWhiteSpace(txtKey2.Text);

            if (isDoubleColumnar)
            {
                btnExecute.Enabled = hasText && hasKey1 && hasKey2;
            }
            else
            {
                btnExecute.Enabled = hasText && hasKey1;
            }
        }

        private void ClearVisualizations()
        {
            dgvColumnar1.Rows.Clear();
            dgvColumnar1.Columns.Clear();
            dgvColumnar2.Rows.Clear();
            dgvColumnar2.Columns.Clear();
            dgvVigenere.Rows.Clear();
            dgvVigenere.Columns.Clear();
            lblViz1.Visible = false;
            lblViz2.Visible = false;
            dgvColumnar1.Visible = false;
            dgvColumnar2.Visible = false;
            dgvVigenere.Visible = false;
        }

        private void btnExecute_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            string key1 = txtKey1.Text;
            string key2 = txtKey2.Text;

            if (!key1.Any(c => Constants.RussianAlphabet.Contains(char.ToUpper(c))))
            {
                MessageBox.Show("Ключ 1 должен содержать хотя бы одну русскую букву!", "Ошибка ввода");
                return;
            }

            bool isDoubleColumnar = cmbAlgorithm.SelectedIndex == 0;
            if (isDoubleColumnar)
            {
                if (!key2.Any(c => Constants.RussianAlphabet.Contains(char.ToUpper(c))))
                {
                    MessageBox.Show("Ключ 2 должен содержать хотя бы одну русскую букву!", "Ошибка ввода");
                    return;
                }
            }

            try
            {
                if (isDoubleColumnar)
                {
                    if (rbEncrypt.Checked)
                        txtOutput.Text = ColumnarMethod.Encrypt(input, key1, key2);
                    else
                        txtOutput.Text = ColumnarMethod.Decrypt(input, key1, key2);

                    dgvVigenere.Visible = false;
                    lblViz1.Visible = true;
                    lblViz2.Visible = true;
                    dgvColumnar1.Visible = true;
                    dgvColumnar2.Visible = true;
                    
                    VisualizeDoubleColumnar();
                }
                else
                {
                    if (rbEncrypt.Checked)
                        txtOutput.Text = VigenereAutokey.Encrypt(input, key1);
                    else
                        txtOutput.Text = VigenereAutokey.Decrypt(input, key1);

                    dgvColumnar1.Visible = false;
                    dgvColumnar2.Visible = false;
                    lblViz2.Visible = false;
                    lblViz1.Visible = true;
                    dgvVigenere.Visible = true;
                    
                    lblViz1.Text = "Визуализация (первые 100 символов):";
                    VisualizeVigenere(input, key1, rbEncrypt.Checked);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при выполнении операции: {ex.Message}", "Ошибка");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            txtKey1.Clear();
            txtKey2.Clear();
            rbEncrypt.Checked = true;
            ClearVisualizations();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        txtInput.Text = File.ReadAllText(dlg.FileName, Encoding.UTF8);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при чтении файла: {ex.Message}", "Ошибка");
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOutput.Text))
            {
                MessageBox.Show("Нет данных для сохранения!", "Ошибка");
                return;
            }

            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(dlg.FileName, txtOutput.Text, Encoding.UTF8);
                        MessageBox.Show("Файл успешно сохранен!", "Успех");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка");
                    }
                }
            }
        }

        // --- VISUALIZATION METHODS ---

        private int[] GetColumnOrder(string key)
        {
            return key.Select((c, i) => new { Char = c, Index = i })
                      .OrderBy(x => Constants.RussianAlphabet.IndexOf(x.Char))
                      .ThenBy(x => x.Index)
                      .Select(x => x.Index)
                      .ToArray();
        }

        private void VisualizeDoubleColumnar()
        {
            string clean = txtInput.Text.ToUpper();
            string cleanKey1 = new string(txtKey1.Text.ToUpper().Where(c => Constants.RussianAlphabet.Contains(c)).ToArray());
            string cleanKey2 = new string(txtKey2.Text.ToUpper().Where(c => Constants.RussianAlphabet.Contains(c)).ToArray());

            if (string.IsNullOrEmpty(cleanKey1) || string.IsNullOrEmpty(cleanKey2)) return;

            bool encrypt = rbEncrypt.Checked;

            if (encrypt)
            {
                lblViz1.Text = "Этап 1 (Ключ 1):";
                lblViz2.Text = "Этап 2 (Ключ 2):";
                string step1 = VisualizeColumnar(dgvColumnar1, clean, cleanKey1, true);
                VisualizeColumnar(dgvColumnar2, step1, cleanKey2, true);
            }
            else
            {
                lblViz1.Text = "Этап 1 (Ключ 2 - Обратно):";
                lblViz2.Text = "Этап 2 (Ключ 1 - Обратно):";
                string step2 = VisualizeColumnar(dgvColumnar1, clean, cleanKey2, false);
                VisualizeColumnar(dgvColumnar2, step2, cleanKey1, false);
            }
        }

        private string VisualizeColumnar(DataGridView dgv, string text, string key, bool encrypt)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();
            int cols = key.Length;

            for (int c = 0; c < cols; c++)
            {
                dgv.Columns.Add(new DataGridViewTextBoxColumn { SortMode = DataGridViewColumnSortMode.NotSortable, Width = 45 });
            }

            List<int> letters = text.Where(ch => Constants.RussianAlphabet.Contains(ch))
                                    .Select(ch => Constants.RussianAlphabet.IndexOf(ch))
                                    .ToList();

            if (letters.Count == 0) return text;

            int rows = (int)Math.Ceiling((double)letters.Count / cols);
            dgv.Rows.Add(rows + 2);

            for (int c = 0; c < cols; c++)
            {
                dgv.Rows[0].Cells[c].Value = key[c];
                dgv.Rows[0].Cells[c].Style.BackColor = Color.LightGray;
                dgv.Rows[1].Cells[c].Value = Constants.RussianAlphabet.IndexOf(key[c]) + 1;
                dgv.Rows[1].Cells[c].Style.BackColor = Color.LightYellow;
            }

            int?[,] matrix = new int?[rows, cols];

            if (encrypt)
            {
                for (int i = 0; i < letters.Count; i++)
                {
                    int r = i / cols;
                    int c = i % cols;
                    matrix[r, c] = letters[i];
                }
            }
            else
            {
                int[] order = GetColumnOrder(key);
                int baseSize = letters.Count / cols;
                int extra = letters.Count % cols;
                int[] colSizes = new int[cols];

                for (int c = 0; c < cols; c++)
                    colSizes[c] = baseSize + (c < extra ? 1 : 0);

                int index = 0;
                for (int k = 0; k < cols; k++)
                {
                    int col = order[k];
                    for (int r = 0; r < colSizes[col]; r++)
                    {
                        matrix[r, col] = letters[index++];
                    }
                }
            }

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (matrix[r, c].HasValue)
                        dgv.Rows[r + 2].Cells[c].Value = Constants.RussianAlphabet[matrix[r, c].Value];

            List<int> result = new List<int>();

            if (encrypt)
            {
                int[] order = GetColumnOrder(key);
                for (int k = 0; k < cols; k++)
                {
                    int col = order[k];
                    for (int r = 0; r < rows; r++)
                        if (matrix[r, col].HasValue)
                            result.Add(matrix[r, col].Value);
                }
            }
            else
            {
                for (int r = 0; r < rows; r++)
                    for (int c = 0; c < cols; c++)
                        if (matrix[r, c].HasValue)
                            result.Add(matrix[r, c].Value);
            }

            return new string(result.Select(i => Constants.RussianAlphabet[i]).ToArray());
        }

        private void VisualizeVigenere(string text, string key, bool encrypt)
        {
            dgvVigenere.Columns.Clear();
            dgvVigenere.Rows.Clear();
            
            text = text.ToUpper();
            key = key.ToUpper();
            
            string cleanKey = new string(key.Where(c => Constants.RussianAlphabet.Contains(c)).ToArray());
            if(string.IsNullOrEmpty(cleanKey)) return;

            List<char> textLetters = text.Where(c => Constants.RussianAlphabet.Contains(c)).Take(MaxVisualizationLength).ToList();
            if(textLetters.Count == 0) return;

            foreach (var _ in textLetters)
            {
                dgvVigenere.Columns.Add(new DataGridViewTextBoxColumn { Width = 45, SortMode = DataGridViewColumnSortMode.NotSortable });
            }

            dgvVigenere.Rows.Add(3);
            dgvVigenere.Rows[0].HeaderCell.Value = "Текст";
            dgvVigenere.Rows[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvVigenere.Rows[1].HeaderCell.Value = "Ключ";
            dgvVigenere.Rows[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvVigenere.Rows[2].HeaderCell.Value = "Итог";
            dgvVigenere.Rows[2].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            List<char> autokey = new List<char>(cleanKey);
            int keyIndex = 0;

            for (int i = 0; i < textLetters.Count; i++)
            {
                char c = textLetters[i];
                char kChar = autokey[keyIndex];
                
                int ci = Constants.RussianAlphabet.IndexOf(c);
                int ki = Constants.RussianAlphabet.IndexOf(kChar);
                char resultChar;

                if (encrypt)
                {
                    resultChar = Constants.RussianAlphabet[(ci + ki) % Constants.RussianAlphabet.Length];
                    autokey.Add(c);
                }
                else
                {
                    resultChar = Constants.RussianAlphabet[(ci - ki + Constants.RussianAlphabet.Length) % Constants.RussianAlphabet.Length];
                    autokey.Add(resultChar);
                }

                dgvVigenere.Rows[0].Cells[i].Value = encrypt ? c.ToString() : resultChar.ToString();
                dgvVigenere.Rows[1].Cells[i].Value = kChar.ToString();
                dgvVigenere.Rows[2].Cells[i].Value = encrypt ? resultChar.ToString() : c.ToString();

                keyIndex++;
            }
        }
    }
}
