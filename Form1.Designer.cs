namespace lab15
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblDesc1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblDesc2 = new System.Windows.Forms.Label();
            this.textBox_n = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label_res2 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblDesc3 = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.lblRes3 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.lblDesc4 = new System.Windows.Forms.Label();
            this.txtA4 = new System.Windows.Forms.TextBox();
            this.txtB4 = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.lblRes4 = new System.Windows.Forms.Label();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.lblDesc5 = new System.Windows.Forms.Label();
            this.txtN5 = new System.Windows.Forms.TextBox();
            this.button5 = new System.Windows.Forms.Button();
            this.listBox5 = new System.Windows.Forms.ListBox();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.lblDesc6 = new System.Windows.Forms.Label();
            this.dataGridView6 = new System.Windows.Forms.DataGridView();
            this.button6 = new System.Windows.Forms.Button();
            this.lblRes6 = new System.Windows.Forms.Label();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.lblDesc7 = new System.Windows.Forms.Label();
            this.txtInput7 = new System.Windows.Forms.TextBox();
            this.button7 = new System.Windows.Forms.Button();
            this.lblRes7 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView6)).BeginInit();
            this.tabPage7.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Controls.Add(this.tabPage7);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(650, 400);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblDesc1);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.textBox1);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.textBox2);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.textBox3);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(642, 374);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Завдання 1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblDesc1
            // 
            this.lblDesc1.AutoSize = true;
            this.lblDesc1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc1.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc1.Location = new System.Drawing.Point(10, 10);
            this.lblDesc1.Name = "lblDesc1";
            this.lblDesc1.Size = new System.Drawing.Size(322, 13);
            this.lblDesc1.TabIndex = 0;
            this.lblDesc1.Text = "Завдання: Обчислити ln|(y - sqrt(|x|))(x - y/(x + x^2/4))|";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(17, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "X:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(50, 47);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(17, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Y:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(50, 77);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(50, 110);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Розрахувати";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Результат:";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(90, 147);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new System.Drawing.Size(150, 20);
            this.textBox3.TabIndex = 7;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lblDesc2);
            this.tabPage2.Controls.Add(this.textBox_n);
            this.tabPage2.Controls.Add(this.button2);
            this.tabPage2.Controls.Add(this.label_res2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(642, 374);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Завдання 2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblDesc2
            // 
            this.lblDesc2.AutoSize = true;
            this.lblDesc2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc2.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc2.Location = new System.Drawing.Point(10, 10);
            this.lblDesc2.Name = "lblDesc2";
            this.lblDesc2.Size = new System.Drawing.Size(321, 13);
            this.lblDesc2.TabIndex = 0;
            this.lblDesc2.Text = "Завдання: Вивести на екран перші чотири ступені n.";
            // 
            // textBox_n
            // 
            this.textBox_n.Location = new System.Drawing.Point(20, 40);
            this.textBox_n.Name = "textBox_n";
            this.textBox_n.Size = new System.Drawing.Size(100, 20);
            this.textBox_n.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(20, 70);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Обчислити";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label_res2
            // 
            this.label_res2.AutoSize = true;
            this.label_res2.Location = new System.Drawing.Point(20, 110);
            this.label_res2.Name = "label_res2";
            this.label_res2.Size = new System.Drawing.Size(0, 13);
            this.label_res2.TabIndex = 3;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblDesc3);
            this.tabPage3.Controls.Add(this.txtA);
            this.tabPage3.Controls.Add(this.txtB);
            this.tabPage3.Controls.Add(this.txtC);
            this.tabPage3.Controls.Add(this.button3);
            this.tabPage3.Controls.Add(this.lblRes3);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(642, 374);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Завдання 3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblDesc3
            // 
            this.lblDesc3.AutoSize = true;
            this.lblDesc3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc3.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc3.Location = new System.Drawing.Point(10, 10);
            this.lblDesc3.Name = "lblDesc3";
            this.lblDesc3.Size = new System.Drawing.Size(381, 13);
            this.lblDesc3.TabIndex = 0;
            this.lblDesc3.Text = "Завдання: Перевірити, чи є трикутник рівнобедреним (a, b, c).";
            // 
            // txtA
            // 
            this.txtA.Location = new System.Drawing.Point(20, 40);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(60, 20);
            this.txtA.TabIndex = 1;
            // 
            // txtB
            // 
            this.txtB.Location = new System.Drawing.Point(20, 70);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(60, 20);
            this.txtB.TabIndex = 2;
            // 
            // txtC
            // 
            this.txtC.Location = new System.Drawing.Point(20, 100);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(60, 20);
            this.txtC.TabIndex = 3;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(20, 130);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(100, 23);
            this.button3.TabIndex = 4;
            this.button3.Text = "Перевірити";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // lblRes3
            // 
            this.lblRes3.AutoSize = true;
            this.lblRes3.Location = new System.Drawing.Point(20, 170);
            this.lblRes3.Name = "lblRes3";
            this.lblRes3.Size = new System.Drawing.Size(0, 13);
            this.lblRes3.TabIndex = 5;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.lblDesc4);
            this.tabPage4.Controls.Add(this.txtA4);
            this.tabPage4.Controls.Add(this.txtB4);
            this.tabPage4.Controls.Add(this.button4);
            this.tabPage4.Controls.Add(this.lblRes4);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(642, 374);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Завдання 4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // lblDesc4
            // 
            this.lblDesc4.AutoSize = true;
            this.lblDesc4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc4.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc4.Location = new System.Drawing.Point(10, 10);
            this.lblDesc4.Name = "lblDesc4";
            this.lblDesc4.Size = new System.Drawing.Size(451, 13);
            this.lblDesc4.TabIndex = 0;
            this.lblDesc4.Text = "Завдання: Чи не призводить додавання A та B до переповнення (>32767).";
            // 
            // txtA4
            // 
            this.txtA4.Location = new System.Drawing.Point(20, 40);
            this.txtA4.Name = "txtA4";
            this.txtA4.Size = new System.Drawing.Size(100, 20);
            this.txtA4.TabIndex = 1;
            // 
            // txtB4
            // 
            this.txtB4.Location = new System.Drawing.Point(20, 70);
            this.txtB4.Name = "txtB4";
            this.txtB4.Size = new System.Drawing.Size(100, 20);
            this.txtB4.TabIndex = 2;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(20, 100);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(100, 23);
            this.button4.TabIndex = 3;
            this.button4.Text = "Перевірити";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // lblRes4
            // 
            this.lblRes4.AutoSize = true;
            this.lblRes4.Location = new System.Drawing.Point(20, 140);
            this.lblRes4.Name = "lblRes4";
            this.lblRes4.Size = new System.Drawing.Size(0, 13);
            this.lblRes4.TabIndex = 4;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.lblDesc5);
            this.tabPage5.Controls.Add(this.txtN5);
            this.tabPage5.Controls.Add(this.button5);
            this.tabPage5.Controls.Add(this.listBox5);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(642, 374);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Завдання 5";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // lblDesc5
            // 
            this.lblDesc5.AutoSize = true;
            this.lblDesc5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc5.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc5.Location = new System.Drawing.Point(10, 10);
            this.lblDesc5.Name = "lblDesc5";
            this.lblDesc5.Size = new System.Drawing.Size(438, 13);
            this.lblDesc5.TabIndex = 0;
            this.lblDesc5.Text = "Завдання: Знайти числа 1..n, запис яких збігається з кінцем квадрата.";
            // 
            // txtN5
            // 
            this.txtN5.Location = new System.Drawing.Point(20, 40);
            this.txtN5.Name = "txtN5";
            this.txtN5.Size = new System.Drawing.Size(100, 20);
            this.txtN5.TabIndex = 1;
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(130, 38);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 23);
            this.button5.TabIndex = 2;
            this.button5.Text = "Знайти";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // listBox5
            // 
            this.listBox5.FormattingEnabled = true;
            this.listBox5.Location = new System.Drawing.Point(20, 80);
            this.listBox5.Name = "listBox5";
            this.listBox5.Size = new System.Drawing.Size(185, 160);
            this.listBox5.TabIndex = 3;
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.lblDesc6);
            this.tabPage6.Controls.Add(this.dataGridView6);
            this.tabPage6.Controls.Add(this.button6);
            this.tabPage6.Controls.Add(this.lblRes6);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(642, 374);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "Завдання 6";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // lblDesc6
            // 
            this.lblDesc6.AutoSize = true;
            this.lblDesc6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc6.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc6.Location = new System.Drawing.Point(10, 10);
            this.lblDesc6.Name = "lblDesc6";
            this.lblDesc6.Size = new System.Drawing.Size(417, 13);
            this.lblDesc6.TabIndex = 0;
            this.lblDesc6.Text = "Завдання: Введіть координати X та Y точок у таблицю (до 30 точок).";
            // 
            // dataGridView6
            // 
            this.dataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView6.Location = new System.Drawing.Point(20, 40);
            this.dataGridView6.Name = "dataGridView6";
            this.dataGridView6.Size = new System.Drawing.Size(260, 180);
            this.dataGridView6.TabIndex = 1;
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(20, 230);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(150, 23);
            this.button6.TabIndex = 2;
            this.button6.Text = "Знайти макс. відстань";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // lblRes6
            // 
            this.lblRes6.AutoSize = true;
            this.lblRes6.Location = new System.Drawing.Point(20, 270);
            this.lblRes6.Name = "lblRes6";
            this.lblRes6.Size = new System.Drawing.Size(0, 13);
            this.lblRes6.TabIndex = 3;
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.lblDesc7);
            this.tabPage7.Controls.Add(this.txtInput7);
            this.tabPage7.Controls.Add(this.button7);
            this.tabPage7.Controls.Add(this.lblRes7);
            this.tabPage7.Location = new System.Drawing.Point(4, 22);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Size = new System.Drawing.Size(642, 374);
            this.tabPage7.TabIndex = 6;
            this.tabPage7.Text = "Завдання 7";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // lblDesc7
            // 
            this.lblDesc7.AutoSize = true;
            this.lblDesc7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblDesc7.ForeColor = System.Drawing.Color.Blue;
            this.lblDesc7.Location = new System.Drawing.Point(10, 10);
            this.lblDesc7.Name = "lblDesc7";
            this.lblDesc7.Size = new System.Drawing.Size(303, 13);
            this.lblDesc7.TabIndex = 0;
            this.lblDesc7.Text = "Завдання: Вивести на екран слова з трьох літер.";
            // 
            // txtInput7
            // 
            this.txtInput7.Location = new System.Drawing.Point(20, 40);
            this.txtInput7.Name = "txtInput7";
            this.txtInput7.Size = new System.Drawing.Size(350, 20);
            this.txtInput7.TabIndex = 1;
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(20, 70);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(120, 23);
            this.button7.TabIndex = 2;
            this.button7.Text = "Знайти слова";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // lblRes7
            // 
            this.lblRes7.AutoSize = true;
            this.lblRes7.Location = new System.Drawing.Point(20, 110);
            this.lblRes7.Name = "lblRes7";
            this.lblRes7.Size = new System.Drawing.Size(0, 13);
            this.lblRes7.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(684, 431);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Лабораторна робота 15 Іващенко А.";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView6)).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.tabPage7.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1, tabPage2, tabPage3, tabPage4, tabPage5, tabPage6, tabPage7;
        private System.Windows.Forms.Label lblDesc1, lblDesc2, lblDesc3, lblDesc4, lblDesc5, lblDesc6, lblDesc7;
        private System.Windows.Forms.Label label1, label2, label3, label_res2, lblRes3, lblRes4, lblRes6, lblRes7;
        private System.Windows.Forms.TextBox textBox1, textBox2, textBox3, textBox_n, txtA, txtB, txtC, txtA4, txtB4, txtN5, txtInput7;
        private System.Windows.Forms.Button button1, button2, button3, button4, button5, button6, button7;
        private System.Windows.Forms.ListBox listBox5;
        private System.Windows.Forms.DataGridView dataGridView6;
    }
}