namespace calculator
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.button_MS = new System.Windows.Forms.Button();
            this.button_MR = new System.Windows.Forms.Button();
            this.button_MC = new System.Windows.Forms.Button();
            this.button_MPLUS = new System.Windows.Forms.Button();
            this.button_Mminus = new System.Windows.Forms.Button();
            this.button_C = new System.Windows.Forms.Button();
            this.button_CE = new System.Windows.Forms.Button();
            this.button_backspace = new System.Windows.Forms.Button();
            this.button_sin = new System.Windows.Forms.Button();
            this.button_cos = new System.Windows.Forms.Button();
            this.button_tg = new System.Windows.Forms.Button();
            this.button_asin = new System.Windows.Forms.Button();
            this.button_acos = new System.Windows.Forms.Button();
            this.button_atg = new System.Windows.Forms.Button();
            this.button_log = new System.Windows.Forms.Button();
            this.button_ln = new System.Windows.Forms.Button();
            this.button_sqrt = new System.Windows.Forms.Button();
            this.button_nfact = new System.Windows.Forms.Button();
            this.button_pi = new System.Windows.Forms.Button();
            this.button_exp = new System.Windows.Forms.Button();
            this.button_0 = new System.Windows.Forms.Button();
            this.button_1 = new System.Windows.Forms.Button();
            this.button_2 = new System.Windows.Forms.Button();
            this.button_3 = new System.Windows.Forms.Button();
            this.button_4 = new System.Windows.Forms.Button();
            this.button_5 = new System.Windows.Forms.Button();
            this.button_6 = new System.Windows.Forms.Button();
            this.button_8 = new System.Windows.Forms.Button();
            this.button_7 = new System.Windows.Forms.Button();
            this.button_9 = new System.Windows.Forms.Button();
            this.button_plus = new System.Windows.Forms.Button();
            this.button_minus = new System.Windows.Forms.Button();
            this.button_mult = new System.Windows.Forms.Button();
            this.button_divide = new System.Windows.Forms.Button();
            this.button_mod = new System.Windows.Forms.Button();
            this.button_equals = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(12, 25);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(399, 78);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            // 
            // button_MS
            // 
            this.button_MS.Location = new System.Drawing.Point(12, 124);
            this.button_MS.Name = "button_MS";
            this.button_MS.Size = new System.Drawing.Size(39, 23);
            this.button_MS.TabIndex = 1;
            this.button_MS.Text = "MS";
            this.button_MS.UseVisualStyleBackColor = true;
            this.button_MS.Click += new System.EventHandler(this.button1_Click);
            // 
            // button_MR
            // 
            this.button_MR.Location = new System.Drawing.Point(57, 124);
            this.button_MR.Name = "button_MR";
            this.button_MR.Size = new System.Drawing.Size(39, 23);
            this.button_MR.TabIndex = 2;
            this.button_MR.Text = "MR";
            this.button_MR.UseVisualStyleBackColor = true;
            this.button_MR.Click += new System.EventHandler(this.button2_Click);
            // 
            // button_MC
            // 
            this.button_MC.Location = new System.Drawing.Point(102, 124);
            this.button_MC.Name = "button_MC";
            this.button_MC.Size = new System.Drawing.Size(39, 23);
            this.button_MC.TabIndex = 3;
            this.button_MC.Text = "MC";
            this.button_MC.UseVisualStyleBackColor = true;
            // 
            // button_MPLUS
            // 
            this.button_MPLUS.Location = new System.Drawing.Point(147, 124);
            this.button_MPLUS.Name = "button_MPLUS";
            this.button_MPLUS.Size = new System.Drawing.Size(39, 23);
            this.button_MPLUS.TabIndex = 4;
            this.button_MPLUS.Text = "M+";
            this.button_MPLUS.UseVisualStyleBackColor = true;
            // 
            // button_Mminus
            // 
            this.button_Mminus.Location = new System.Drawing.Point(192, 124);
            this.button_Mminus.Name = "button_Mminus";
            this.button_Mminus.Size = new System.Drawing.Size(39, 23);
            this.button_Mminus.TabIndex = 5;
            this.button_Mminus.Text = "M-";
            this.button_Mminus.UseVisualStyleBackColor = true;
            // 
            // button_C
            // 
            this.button_C.Location = new System.Drawing.Point(237, 124);
            this.button_C.Name = "button_C";
            this.button_C.Size = new System.Drawing.Size(39, 23);
            this.button_C.TabIndex = 6;
            this.button_C.Text = "C";
            this.button_C.UseVisualStyleBackColor = true;
            // 
            // button_CE
            // 
            this.button_CE.Location = new System.Drawing.Point(282, 124);
            this.button_CE.Name = "button_CE";
            this.button_CE.Size = new System.Drawing.Size(39, 23);
            this.button_CE.TabIndex = 7;
            this.button_CE.Text = "CE";
            this.button_CE.UseVisualStyleBackColor = true;
            // 
            // button_backspace
            // 
            this.button_backspace.Location = new System.Drawing.Point(327, 124);
            this.button_backspace.Name = "button_backspace";
            this.button_backspace.Size = new System.Drawing.Size(84, 23);
            this.button_backspace.TabIndex = 8;
            this.button_backspace.Text = "Backspace";
            this.button_backspace.UseVisualStyleBackColor = true;
            // 
            // button_sin
            // 
            this.button_sin.Location = new System.Drawing.Point(12, 154);
            this.button_sin.Name = "button_sin";
            this.button_sin.Size = new System.Drawing.Size(45, 23);
            this.button_sin.TabIndex = 9;
            this.button_sin.Text = "sin";
            this.button_sin.UseVisualStyleBackColor = true;
            // 
            // button_cos
            // 
            this.button_cos.Location = new System.Drawing.Point(12, 183);
            this.button_cos.Name = "button_cos";
            this.button_cos.Size = new System.Drawing.Size(45, 23);
            this.button_cos.TabIndex = 10;
            this.button_cos.Text = "cos";
            this.button_cos.UseVisualStyleBackColor = true;
            // 
            // button_tg
            // 
            this.button_tg.Location = new System.Drawing.Point(12, 212);
            this.button_tg.Name = "button_tg";
            this.button_tg.Size = new System.Drawing.Size(45, 23);
            this.button_tg.TabIndex = 11;
            this.button_tg.Text = "tg";
            this.button_tg.UseVisualStyleBackColor = true;
            // 
            // button_asin
            // 
            this.button_asin.Location = new System.Drawing.Point(12, 241);
            this.button_asin.Name = "button_asin";
            this.button_asin.Size = new System.Drawing.Size(45, 23);
            this.button_asin.TabIndex = 12;
            this.button_asin.Text = "asin";
            this.button_asin.UseVisualStyleBackColor = true;
            // 
            // button_acos
            // 
            this.button_acos.Location = new System.Drawing.Point(12, 270);
            this.button_acos.Name = "button_acos";
            this.button_acos.Size = new System.Drawing.Size(45, 23);
            this.button_acos.TabIndex = 13;
            this.button_acos.Text = "acos";
            this.button_acos.UseVisualStyleBackColor = true;
            // 
            // button_atg
            // 
            this.button_atg.Location = new System.Drawing.Point(12, 299);
            this.button_atg.Name = "button_atg";
            this.button_atg.Size = new System.Drawing.Size(45, 23);
            this.button_atg.TabIndex = 14;
            this.button_atg.Text = "atg";
            this.button_atg.UseVisualStyleBackColor = true;
            // 
            // button_log
            // 
            this.button_log.Location = new System.Drawing.Point(12, 328);
            this.button_log.Name = "button_log";
            this.button_log.Size = new System.Drawing.Size(45, 23);
            this.button_log.TabIndex = 15;
            this.button_log.Text = "log";
            this.button_log.UseVisualStyleBackColor = true;
            // 
            // button_ln
            // 
            this.button_ln.Location = new System.Drawing.Point(12, 357);
            this.button_ln.Name = "button_ln";
            this.button_ln.Size = new System.Drawing.Size(45, 23);
            this.button_ln.TabIndex = 16;
            this.button_ln.Text = "ln";
            this.button_ln.UseVisualStyleBackColor = true;
            // 
            // button_sqrt
            // 
            this.button_sqrt.Location = new System.Drawing.Point(12, 386);
            this.button_sqrt.Name = "button_sqrt";
            this.button_sqrt.Size = new System.Drawing.Size(45, 23);
            this.button_sqrt.TabIndex = 17;
            this.button_sqrt.Text = "sqrt";
            this.button_sqrt.UseVisualStyleBackColor = true;
            // 
            // button_nfact
            // 
            this.button_nfact.Location = new System.Drawing.Point(12, 415);
            this.button_nfact.Name = "button_nfact";
            this.button_nfact.Size = new System.Drawing.Size(45, 23);
            this.button_nfact.TabIndex = 18;
            this.button_nfact.Text = "n!";
            this.button_nfact.UseVisualStyleBackColor = true;
            // 
            // button_pi
            // 
            this.button_pi.Location = new System.Drawing.Point(57, 153);
            this.button_pi.Name = "button_pi";
            this.button_pi.Size = new System.Drawing.Size(39, 23);
            this.button_pi.TabIndex = 19;
            this.button_pi.Text = "π";
            this.button_pi.UseVisualStyleBackColor = true;
            this.button_pi.Click += new System.EventHandler(this.button19_Click);
            // 
            // button_exp
            // 
            this.button_exp.Location = new System.Drawing.Point(57, 183);
            this.button_exp.Name = "button_exp";
            this.button_exp.Size = new System.Drawing.Size(39, 23);
            this.button_exp.TabIndex = 20;
            this.button_exp.Text = "E";
            this.button_exp.UseVisualStyleBackColor = true;
            // 
            // button_0
            // 
            this.button_0.Location = new System.Drawing.Point(201, 386);
            this.button_0.Name = "button_0";
            this.button_0.Size = new System.Drawing.Size(75, 52);
            this.button_0.TabIndex = 21;
            this.button_0.Text = "0";
            this.button_0.UseVisualStyleBackColor = true;
            this.button_0.Click += new System.EventHandler(this.button21_Click);
            // 
            // button_1
            // 
            this.button_1.Location = new System.Drawing.Point(120, 328);
            this.button_1.Name = "button_1";
            this.button_1.Size = new System.Drawing.Size(75, 52);
            this.button_1.TabIndex = 22;
            this.button_1.Text = "1";
            this.button_1.UseVisualStyleBackColor = true;
            // 
            // button_2
            // 
            this.button_2.Location = new System.Drawing.Point(201, 328);
            this.button_2.Name = "button_2";
            this.button_2.Size = new System.Drawing.Size(75, 52);
            this.button_2.TabIndex = 23;
            this.button_2.Text = "2";
            this.button_2.UseVisualStyleBackColor = true;
            // 
            // button_3
            // 
            this.button_3.Location = new System.Drawing.Point(282, 328);
            this.button_3.Name = "button_3";
            this.button_3.Size = new System.Drawing.Size(75, 52);
            this.button_3.TabIndex = 24;
            this.button_3.Text = "3";
            this.button_3.UseVisualStyleBackColor = true;
            // 
            // button_4
            // 
            this.button_4.Location = new System.Drawing.Point(120, 270);
            this.button_4.Name = "button_4";
            this.button_4.Size = new System.Drawing.Size(75, 52);
            this.button_4.TabIndex = 25;
            this.button_4.Text = "4";
            this.button_4.UseVisualStyleBackColor = true;
            // 
            // button_5
            // 
            this.button_5.Location = new System.Drawing.Point(201, 270);
            this.button_5.Name = "button_5";
            this.button_5.Size = new System.Drawing.Size(75, 52);
            this.button_5.TabIndex = 26;
            this.button_5.Text = "5";
            this.button_5.UseVisualStyleBackColor = true;
            // 
            // button_6
            // 
            this.button_6.Location = new System.Drawing.Point(282, 270);
            this.button_6.Name = "button_6";
            this.button_6.Size = new System.Drawing.Size(75, 52);
            this.button_6.TabIndex = 27;
            this.button_6.Text = "6";
            this.button_6.UseVisualStyleBackColor = true;
            // 
            // button_8
            // 
            this.button_8.Location = new System.Drawing.Point(201, 212);
            this.button_8.Name = "button_8";
            this.button_8.Size = new System.Drawing.Size(75, 52);
            this.button_8.TabIndex = 28;
            this.button_8.Text = "8";
            this.button_8.UseVisualStyleBackColor = true;
            // 
            // button_7
            // 
            this.button_7.Location = new System.Drawing.Point(120, 212);
            this.button_7.Name = "button_7";
            this.button_7.Size = new System.Drawing.Size(75, 52);
            this.button_7.TabIndex = 29;
            this.button_7.Text = "7";
            this.button_7.UseVisualStyleBackColor = true;
            // 
            // button_9
            // 
            this.button_9.Location = new System.Drawing.Point(282, 212);
            this.button_9.Name = "button_9";
            this.button_9.Size = new System.Drawing.Size(75, 52);
            this.button_9.TabIndex = 30;
            this.button_9.Text = "9";
            this.button_9.UseVisualStyleBackColor = true;
            // 
            // button_plus
            // 
            this.button_plus.Location = new System.Drawing.Point(363, 154);
            this.button_plus.Name = "button_plus";
            this.button_plus.Size = new System.Drawing.Size(48, 43);
            this.button_plus.TabIndex = 31;
            this.button_plus.Text = "+";
            this.button_plus.UseVisualStyleBackColor = true;
            this.button_plus.Click += new System.EventHandler(this.button31_Click);
            // 
            // button_minus
            // 
            this.button_minus.Location = new System.Drawing.Point(363, 203);
            this.button_minus.Name = "button_minus";
            this.button_minus.Size = new System.Drawing.Size(48, 43);
            this.button_minus.TabIndex = 32;
            this.button_minus.Text = "-";
            this.button_minus.UseVisualStyleBackColor = true;
            // 
            // button_mult
            // 
            this.button_mult.Location = new System.Drawing.Point(363, 252);
            this.button_mult.Name = "button_mult";
            this.button_mult.Size = new System.Drawing.Size(48, 43);
            this.button_mult.TabIndex = 33;
            this.button_mult.Text = "*";
            this.button_mult.UseVisualStyleBackColor = true;
            // 
            // button_divide
            // 
            this.button_divide.Location = new System.Drawing.Point(363, 301);
            this.button_divide.Name = "button_divide";
            this.button_divide.Size = new System.Drawing.Size(48, 43);
            this.button_divide.TabIndex = 34;
            this.button_divide.Text = "/";
            this.button_divide.UseVisualStyleBackColor = true;
            // 
            // button_mod
            // 
            this.button_mod.Location = new System.Drawing.Point(363, 350);
            this.button_mod.Name = "button_mod";
            this.button_mod.Size = new System.Drawing.Size(48, 43);
            this.button_mod.TabIndex = 35;
            this.button_mod.Text = "mod";
            this.button_mod.UseVisualStyleBackColor = true;
            // 
            // button_equals
            // 
            this.button_equals.Location = new System.Drawing.Point(363, 399);
            this.button_equals.Name = "button_equals";
            this.button_equals.Size = new System.Drawing.Size(48, 39);
            this.button_equals.TabIndex = 36;
            this.button_equals.Text = "=";
            this.button_equals.UseVisualStyleBackColor = true;
            this.button_equals.Click += new System.EventHandler(this.button36_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(423, 450);
            this.Controls.Add(this.button_equals);
            this.Controls.Add(this.button_mod);
            this.Controls.Add(this.button_divide);
            this.Controls.Add(this.button_mult);
            this.Controls.Add(this.button_minus);
            this.Controls.Add(this.button_plus);
            this.Controls.Add(this.button_9);
            this.Controls.Add(this.button_7);
            this.Controls.Add(this.button_8);
            this.Controls.Add(this.button_6);
            this.Controls.Add(this.button_5);
            this.Controls.Add(this.button_4);
            this.Controls.Add(this.button_3);
            this.Controls.Add(this.button_2);
            this.Controls.Add(this.button_1);
            this.Controls.Add(this.button_0);
            this.Controls.Add(this.button_exp);
            this.Controls.Add(this.button_pi);
            this.Controls.Add(this.button_nfact);
            this.Controls.Add(this.button_sqrt);
            this.Controls.Add(this.button_ln);
            this.Controls.Add(this.button_log);
            this.Controls.Add(this.button_atg);
            this.Controls.Add(this.button_acos);
            this.Controls.Add(this.button_asin);
            this.Controls.Add(this.button_tg);
            this.Controls.Add(this.button_cos);
            this.Controls.Add(this.button_sin);
            this.Controls.Add(this.button_backspace);
            this.Controls.Add(this.button_CE);
            this.Controls.Add(this.button_C);
            this.Controls.Add(this.button_Mminus);
            this.Controls.Add(this.button_MPLUS);
            this.Controls.Add(this.button_MC);
            this.Controls.Add(this.button_MR);
            this.Controls.Add(this.button_MS);
            this.Controls.Add(this.richTextBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button button_MS;
        private System.Windows.Forms.Button button_MR;
        private System.Windows.Forms.Button button_MC;
        private System.Windows.Forms.Button button_MPLUS;
        private System.Windows.Forms.Button button_Mminus;
        private System.Windows.Forms.Button button_C;
        private System.Windows.Forms.Button button_CE;
        private System.Windows.Forms.Button button_backspace;
        private System.Windows.Forms.Button button_sin;
        private System.Windows.Forms.Button button_cos;
        private System.Windows.Forms.Button button_tg;
        private System.Windows.Forms.Button button_asin;
        private System.Windows.Forms.Button button_acos;
        private System.Windows.Forms.Button button_atg;
        private System.Windows.Forms.Button button_log;
        private System.Windows.Forms.Button button_ln;
        private System.Windows.Forms.Button button_sqrt;
        private System.Windows.Forms.Button button_nfact;
        private System.Windows.Forms.Button button_pi;
        private System.Windows.Forms.Button button_exp;
        private System.Windows.Forms.Button button_0;
        private System.Windows.Forms.Button button_1;
        private System.Windows.Forms.Button button_2;
        private System.Windows.Forms.Button button_3;
        private System.Windows.Forms.Button button_4;
        private System.Windows.Forms.Button button_5;
        private System.Windows.Forms.Button button_6;
        private System.Windows.Forms.Button button_8;
        private System.Windows.Forms.Button button_7;
        private System.Windows.Forms.Button button_9;
        private System.Windows.Forms.Button button_plus;
        private System.Windows.Forms.Button button_minus;
        private System.Windows.Forms.Button button_mult;
        private System.Windows.Forms.Button button_divide;
        private System.Windows.Forms.Button button_mod;
        private System.Windows.Forms.Button button_equals;
    }
}

