using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lab15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Налаштування таблиці для 6 завдання (дві колонки X та Y)
            dataGridView6.ColumnCount = 2;
            dataGridView6.Columns[0].Name = "X";
            dataGridView6.Columns[1].Name = "Y";
            dataGridView6.Columns[0].Width = 80;
            dataGridView6.Columns[1].Width = 80;
        }

        // Завдання 1
        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double x) && double.TryParse(textBox2.Text, out double y))
            {
                double denominator = x + (x * x) / 4.0;
                if (Math.Abs(denominator) < 1e-9) { textBox3.Text = "Ділення на 0"; return; }
                double expr = (y - Math.Sqrt(Math.Abs(x))) * (x - y / denominator);
                textBox3.Text = Math.Log(Math.Abs(expr)).ToString("F4");
            }
        }

        // Завдання 2
        private void button2_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox_n.Text, out double n))
                label_res2.Text = $"n^1={n}; n^2={n * n}; n^3={Math.Pow(n, 3)}; n^4={Math.Pow(n, 4)}";
        }

        // Завдання 3
        private void button3_Click(object sender, EventArgs e)
        {
            double.TryParse(txtA.Text, out double a);
            double.TryParse(txtB.Text, out double b);
            double.TryParse(txtC.Text, out double c);
            bool res = (a == b || b == c || a == c);
            lblRes3.Text = "Результат: " + res.ToString();
        }

        // Завдання 4
        private void button4_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtA4.Text, out int a) && int.TryParse(txtB4.Text, out int b))
            {
                long sum = (long)a + b;
                lblRes4.Text = sum > 32767 ? "Переповнення!" : "Сума: " + sum;
            }
        }

        //Завдання 5
        private void button5_Click(object sender, EventArgs e)
        {
            listBox5.Items.Clear();
            if (long.TryParse(txtN5.Text, out long n))
                for (long i = 1; i <= n; i++)
                    if ((i * i).ToString().EndsWith(i.ToString())) listBox5.Items.Add(i);
        }

        // Завдання 6
        private void button6_Click(object sender, EventArgs e)
        {
            List<double> xs = new List<double>();
            List<double> ys = new List<double>();
            try
            {
                foreach (DataGridViewRow row in dataGridView6.Rows)
                {
                    if (row.Cells[0].Value == null || row.Cells[1].Value == null) continue;
                    xs.Add(Convert.ToDouble(row.Cells[0].Value));
                    ys.Add(Convert.ToDouble(row.Cells[1].Value));
                }
            }
            catch { MessageBox.Show("Введіть числа!"); return; }

            if (xs.Count < 2) return;
            double maxD = -1; int p1 = 0, p2 = 0;
            for (int i = 0; i < xs.Count; i++)
                for (int j = i + 1; j < xs.Count; j++)
                {
                    double d = Math.Sqrt(Math.Pow(xs[i] - xs[j], 2) + Math.Pow(ys[i] - ys[j], 2));
                    if (d > maxD) { maxD = d; p1 = i + 1; p2 = j + 1; }
                }
            lblRes6.Text = $"Макс. відстань між №{p1} та №{p2}: {maxD:F2}";
        }

        // Завдання 7
        private void button7_Click(object sender, EventArgs e)
        {
            string t = txtInput7.Text.TrimEnd('.');
            var words = t.Split(new char[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            lblRes7.Text = "Знайдено: " + string.Join(", ", words.Where(w => w.Length == 3));
        }
    }
}