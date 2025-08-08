namespace CalculatorApp
{
    partial class Form1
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
            button0 = new Button();
            buttonEqual = new Button();
            buttonDot = new Button();
            buttonminus = new Button();
            textOutput = new TextBox();
            buttonPlus = new Button();
            button1 = new Button();
            button3 = new Button();
            button2 = new Button();
            buttonStar = new Button();
            button4 = new Button();
            button6 = new Button();
            button5 = new Button();
            buttonSlash = new Button();
            button7 = new Button();
            button9 = new Button();
            button8 = new Button();
            buttonBack = new Button();
            buttonClear = new Button();
            buttonPercent = new Button();
            buttonClearEntry = new Button();
            menuStrip1 = new MenuStrip();
            standardToolStripMenuItem = new ToolStripMenuItem();
            standardToolStripMenuItem1 = new ToolStripMenuItem();
            scientificToolStripMenuItem = new ToolStripMenuItem();
            buttonE = new Button();
            buttonParentheses1 = new Button();
            button1x = new Button();
            buttonSin = new Button();
            buttonSinh = new Button();
            buttonPi = new Button();
            buttonParentheses2 = new Button();
            buttonFactorial = new Button();
            buttonCos = new Button();
            button19 = new Button();
            buttonx2 = new Button();
            buttonLog = new Button();
            buttonSquare = new Button();
            buttonTan = new Button();
            button24 = new Button();
            buttonx3 = new Button();
            buttonLn = new Button();
            buttonPower = new Button();
            buttonEXP = new Button();
            buttonMod = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // button0
            // 
            button0.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button0.Location = new Point(84, 398);
            button0.Name = "button0";
            button0.Size = new Size(58, 70);
            button0.TabIndex = 0;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += EnterNumbers;
            // 
            // buttonEqual
            // 
            buttonEqual.BackColor = Color.Khaki;
            buttonEqual.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonEqual.Location = new Point(148, 398);
            buttonEqual.Name = "buttonEqual";
            buttonEqual.Size = new Size(58, 70);
            buttonEqual.TabIndex = 1;
            buttonEqual.Text = "=";
            buttonEqual.UseVisualStyleBackColor = false;
            buttonEqual.Click += button_Equals_click;
            // 
            // buttonDot
            // 
            buttonDot.BackColor = Color.Khaki;
            buttonDot.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonDot.Location = new Point(20, 398);
            buttonDot.Name = "buttonDot";
            buttonDot.Size = new Size(58, 70);
            buttonDot.TabIndex = 2;
            buttonDot.Text = ".";
            buttonDot.UseVisualStyleBackColor = false;
            buttonDot.Click += EnterNumbers;
            // 
            // buttonminus
            // 
            buttonminus.BackColor = Color.Tomato;
            buttonminus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonminus.Location = new Point(212, 398);
            buttonminus.Name = "buttonminus";
            buttonminus.Size = new Size(58, 70);
            buttonminus.TabIndex = 3;
            buttonminus.Text = "-";
            buttonminus.UseVisualStyleBackColor = false;
            buttonminus.Click += button_Op_Click;
            // 
            // textOutput
            // 
            textOutput.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textOutput.Location = new Point(20, 31);
            textOutput.Multiline = true;
            textOutput.Name = "textOutput";
            textOutput.Size = new Size(522, 57);
            textOutput.TabIndex = 4;
            textOutput.TextChanged += textOutput_TextChanged;
            // 
            // buttonPlus
            // 
            buttonPlus.BackColor = Color.Tomato;
            buttonPlus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonPlus.Location = new Point(212, 322);
            buttonPlus.Name = "buttonPlus";
            buttonPlus.Size = new Size(58, 70);
            buttonPlus.TabIndex = 8;
            buttonPlus.Text = "+";
            buttonPlus.UseVisualStyleBackColor = false;
            buttonPlus.Click += button_Op_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.Location = new Point(20, 322);
            button1.Name = "button1";
            button1.Size = new Size(58, 70);
            button1.TabIndex = 7;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += EnterNumbers;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button3.Location = new Point(148, 322);
            button3.Name = "button3";
            button3.Size = new Size(58, 70);
            button3.TabIndex = 6;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += EnterNumbers;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button2.Location = new Point(84, 322);
            button2.Name = "button2";
            button2.Size = new Size(58, 70);
            button2.TabIndex = 5;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += EnterNumbers;
            // 
            // buttonStar
            // 
            buttonStar.BackColor = Color.Tomato;
            buttonStar.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonStar.Location = new Point(210, 246);
            buttonStar.Name = "buttonStar";
            buttonStar.Size = new Size(58, 70);
            buttonStar.TabIndex = 12;
            buttonStar.Text = "*";
            buttonStar.UseVisualStyleBackColor = false;
            buttonStar.Click += button_Op_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button4.Location = new Point(18, 246);
            button4.Name = "button4";
            button4.Size = new Size(58, 70);
            button4.TabIndex = 11;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += EnterNumbers;
            // 
            // button6
            // 
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button6.Location = new Point(146, 246);
            button6.Name = "button6";
            button6.Size = new Size(58, 70);
            button6.TabIndex = 10;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += EnterNumbers;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button5.Location = new Point(82, 246);
            button5.Name = "button5";
            button5.Size = new Size(58, 70);
            button5.TabIndex = 9;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += EnterNumbers;
            // 
            // buttonSlash
            // 
            buttonSlash.BackColor = Color.Tomato;
            buttonSlash.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonSlash.Location = new Point(212, 170);
            buttonSlash.Name = "buttonSlash";
            buttonSlash.Size = new Size(58, 70);
            buttonSlash.TabIndex = 16;
            buttonSlash.Text = "/";
            buttonSlash.UseVisualStyleBackColor = false;
            buttonSlash.Click += button_Op_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button7.Location = new Point(20, 170);
            button7.Name = "button7";
            button7.Size = new Size(58, 70);
            button7.TabIndex = 15;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += EnterNumbers;
            // 
            // button9
            // 
            button9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button9.Location = new Point(148, 170);
            button9.Name = "button9";
            button9.Size = new Size(58, 70);
            button9.TabIndex = 14;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += EnterNumbers;
            // 
            // button8
            // 
            button8.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button8.Location = new Point(84, 170);
            button8.Name = "button8";
            button8.Size = new Size(58, 70);
            button8.TabIndex = 13;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += EnterNumbers;
            // 
            // buttonBack
            // 
            buttonBack.BackColor = Color.LemonChiffon;
            buttonBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonBack.Location = new Point(20, 94);
            buttonBack.Name = "buttonBack";
            buttonBack.Size = new Size(58, 70);
            buttonBack.TabIndex = 20;
            buttonBack.Text = "←";
            buttonBack.UseVisualStyleBackColor = false;
            buttonBack.Click += button_Back;
            // 
            // buttonClear
            // 
            buttonClear.BackColor = Color.LemonChiffon;
            buttonClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonClear.Location = new Point(82, 94);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(58, 70);
            buttonClear.TabIndex = 19;
            buttonClear.Text = "C";
            buttonClear.UseVisualStyleBackColor = false;
            buttonClear.Click += button_Clear_click;
            // 
            // buttonPercent
            // 
            buttonPercent.BackColor = Color.Tomato;
            buttonPercent.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonPercent.Location = new Point(210, 94);
            buttonPercent.Name = "buttonPercent";
            buttonPercent.Size = new Size(58, 70);
            buttonPercent.TabIndex = 18;
            buttonPercent.Text = "%";
            buttonPercent.UseVisualStyleBackColor = false;
            buttonPercent.Click += button_Op_Click;
            // 
            // buttonClearEntry
            // 
            buttonClearEntry.BackColor = Color.LemonChiffon;
            buttonClearEntry.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonClearEntry.Location = new Point(146, 94);
            buttonClearEntry.Name = "buttonClearEntry";
            buttonClearEntry.Size = new Size(58, 70);
            buttonClearEntry.TabIndex = 17;
            buttonClearEntry.Text = "CE";
            buttonClearEntry.UseVisualStyleBackColor = false;
            buttonClearEntry.Click += button_clearEntery_click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { standardToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(561, 28);
            menuStrip1.TabIndex = 21;
            menuStrip1.Text = "menuStrip1";
            // 
            // standardToolStripMenuItem
            // 
            standardToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { standardToolStripMenuItem1, scientificToolStripMenuItem });
            standardToolStripMenuItem.Name = "standardToolStripMenuItem";
            standardToolStripMenuItem.Size = new Size(89, 24);
            standardToolStripMenuItem.Text = "Calculatur";
            // 
            // standardToolStripMenuItem1
            // 
            standardToolStripMenuItem1.Name = "standardToolStripMenuItem1";
            standardToolStripMenuItem1.Size = new Size(156, 26);
            standardToolStripMenuItem1.Text = "Standard";
            standardToolStripMenuItem1.Click += standardToolStripMenuItem1_Click;
            // 
            // scientificToolStripMenuItem
            // 
            scientificToolStripMenuItem.Name = "scientificToolStripMenuItem";
            scientificToolStripMenuItem.Size = new Size(156, 26);
            scientificToolStripMenuItem.Text = "Scientific ";
            scientificToolStripMenuItem.Click += scientificToolStripMenuItem_Click;
            // 
            // buttonE
            // 
            buttonE.BackColor = Color.Tomato;
            buttonE.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonE.Location = new Point(294, 94);
            buttonE.Name = "buttonE";
            buttonE.Size = new Size(58, 70);
            buttonE.TabIndex = 26;
            buttonE.Text = "e";
            buttonE.UseVisualStyleBackColor = false;
            buttonE.Click += button_Op_Click;
            // 
            // buttonParentheses1
            // 
            buttonParentheses1.BackColor = Color.Tomato;
            buttonParentheses1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonParentheses1.Location = new Point(294, 170);
            buttonParentheses1.Name = "buttonParentheses1";
            buttonParentheses1.Size = new Size(58, 70);
            buttonParentheses1.TabIndex = 25;
            buttonParentheses1.Text = "(";
            buttonParentheses1.UseVisualStyleBackColor = false;
            buttonParentheses1.Click += button_Op_Click;
            // 
            // button1x
            // 
            button1x.BackColor = Color.Tomato;
            button1x.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1x.Location = new Point(292, 246);
            button1x.Name = "button1x";
            button1x.Size = new Size(58, 70);
            button1x.TabIndex = 24;
            button1x.Text = "1/x";
            button1x.UseVisualStyleBackColor = false;
            button1x.Click += button_Op_Click;
            // 
            // buttonSin
            // 
            buttonSin.BackColor = Color.Tomato;
            buttonSin.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            buttonSin.Location = new Point(294, 322);
            buttonSin.Name = "buttonSin";
            buttonSin.Size = new Size(58, 70);
            buttonSin.TabIndex = 23;
            buttonSin.Text = "sin";
            buttonSin.UseVisualStyleBackColor = false;
            buttonSin.Click += button_Op_Click;
            // 
            // buttonSinh
            // 
            buttonSinh.BackColor = Color.Tomato;
            buttonSinh.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            buttonSinh.Location = new Point(294, 398);
            buttonSinh.Name = "buttonSinh";
            buttonSinh.Size = new Size(58, 70);
            buttonSinh.TabIndex = 22;
            buttonSinh.Text = "sinh";
            buttonSinh.UseVisualStyleBackColor = false;
            buttonSinh.Click += button_Op_Click;
            // 
            // buttonPi
            // 
            buttonPi.BackColor = Color.Tomato;
            buttonPi.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonPi.Location = new Point(358, 94);
            buttonPi.Name = "buttonPi";
            buttonPi.Size = new Size(58, 70);
            buttonPi.TabIndex = 31;
            buttonPi.Text = "pi";
            buttonPi.UseVisualStyleBackColor = false;
            buttonPi.Click += button_Op_Click;
            // 
            // buttonParentheses2
            // 
            buttonParentheses2.BackColor = Color.Tomato;
            buttonParentheses2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonParentheses2.Location = new Point(358, 170);
            buttonParentheses2.Name = "buttonParentheses2";
            buttonParentheses2.Size = new Size(58, 70);
            buttonParentheses2.TabIndex = 30;
            buttonParentheses2.Text = ")";
            buttonParentheses2.UseVisualStyleBackColor = false;
            buttonParentheses2.Click += button_Op_Click;
            // 
            // buttonFactorial
            // 
            buttonFactorial.BackColor = Color.Tomato;
            buttonFactorial.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonFactorial.Location = new Point(356, 246);
            buttonFactorial.Name = "buttonFactorial";
            buttonFactorial.Size = new Size(58, 70);
            buttonFactorial.TabIndex = 29;
            buttonFactorial.Text = "n!";
            buttonFactorial.UseVisualStyleBackColor = false;
            buttonFactorial.Click += button_Op_Click;
            // 
            // buttonCos
            // 
            buttonCos.BackColor = Color.Tomato;
            buttonCos.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            buttonCos.Location = new Point(358, 322);
            buttonCos.Name = "buttonCos";
            buttonCos.Size = new Size(58, 70);
            buttonCos.TabIndex = 28;
            buttonCos.Text = "cos";
            buttonCos.UseVisualStyleBackColor = false;
            buttonCos.Click += button_Op_Click;
            // 
            // button19
            // 
            button19.BackColor = Color.Tomato;
            button19.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            button19.Location = new Point(358, 398);
            button19.Name = "button19";
            button19.Size = new Size(58, 70);
            button19.TabIndex = 27;
            button19.Text = "cosh";
            button19.UseVisualStyleBackColor = false;
            button19.Click += button_Op_Click;
            // 
            // buttonx2
            // 
            buttonx2.BackColor = Color.Tomato;
            buttonx2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonx2.Location = new Point(422, 94);
            buttonx2.Name = "buttonx2";
            buttonx2.Size = new Size(58, 70);
            buttonx2.TabIndex = 36;
            buttonx2.Text = "x²";
            buttonx2.UseVisualStyleBackColor = false;
            buttonx2.Click += button_Op_Click;
            // 
            // buttonLog
            // 
            buttonLog.BackColor = Color.Tomato;
            buttonLog.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonLog.Location = new Point(422, 170);
            buttonLog.Name = "buttonLog";
            buttonLog.Size = new Size(58, 70);
            buttonLog.TabIndex = 35;
            buttonLog.Text = "log";
            buttonLog.UseVisualStyleBackColor = false;
            buttonLog.Click += button_Op_Click;
            // 
            // buttonSquare
            // 
            buttonSquare.BackColor = Color.Tomato;
            buttonSquare.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonSquare.Location = new Point(420, 246);
            buttonSquare.Name = "buttonSquare";
            buttonSquare.Size = new Size(58, 70);
            buttonSquare.TabIndex = 34;
            buttonSquare.Text = "√";
            buttonSquare.UseVisualStyleBackColor = false;
            buttonSquare.Click += button_Op_Click;
            // 
            // buttonTan
            // 
            buttonTan.BackColor = Color.Tomato;
            buttonTan.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            buttonTan.Location = new Point(422, 322);
            buttonTan.Name = "buttonTan";
            buttonTan.Size = new Size(58, 70);
            buttonTan.TabIndex = 33;
            buttonTan.Text = "tan";
            buttonTan.UseVisualStyleBackColor = false;
            buttonTan.Click += button_Op_Click;
            // 
            // button24
            // 
            button24.BackColor = Color.Tomato;
            button24.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            button24.Location = new Point(422, 398);
            button24.Name = "button24";
            button24.Size = new Size(58, 70);
            button24.TabIndex = 32;
            button24.Text = "tanh";
            button24.UseVisualStyleBackColor = false;
            button24.Click += button_Op_Click;
            // 
            // buttonx3
            // 
            buttonx3.BackColor = Color.Tomato;
            buttonx3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonx3.Location = new Point(486, 94);
            buttonx3.Name = "buttonx3";
            buttonx3.Size = new Size(58, 70);
            buttonx3.TabIndex = 41;
            buttonx3.Text = "x³";
            buttonx3.UseVisualStyleBackColor = false;
            buttonx3.Click += button_Op_Click;
            // 
            // buttonLn
            // 
            buttonLn.BackColor = Color.Tomato;
            buttonLn.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonLn.Location = new Point(486, 170);
            buttonLn.Name = "buttonLn";
            buttonLn.Size = new Size(58, 70);
            buttonLn.TabIndex = 40;
            buttonLn.Text = "ln";
            buttonLn.UseVisualStyleBackColor = false;
            buttonLn.Click += button_Op_Click;
            // 
            // buttonPower
            // 
            buttonPower.BackColor = Color.Tomato;
            buttonPower.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonPower.Location = new Point(484, 246);
            buttonPower.Name = "buttonPower";
            buttonPower.Size = new Size(58, 70);
            buttonPower.TabIndex = 39;
            buttonPower.Text = "^";
            buttonPower.UseVisualStyleBackColor = false;
            buttonPower.Click += button_Op_Click;
            // 
            // buttonEXP
            // 
            buttonEXP.BackColor = Color.Tomato;
            buttonEXP.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEXP.Location = new Point(486, 322);
            buttonEXP.Name = "buttonEXP";
            buttonEXP.Size = new Size(58, 70);
            buttonEXP.TabIndex = 38;
            buttonEXP.Text = "EXP";
            buttonEXP.UseVisualStyleBackColor = false;
            buttonEXP.Click += button_Op_Click;
            // 
            // buttonMod
            // 
            buttonMod.BackColor = Color.Tomato;
            buttonMod.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            buttonMod.Location = new Point(486, 398);
            buttonMod.Name = "buttonMod";
            buttonMod.Size = new Size(58, 70);
            buttonMod.TabIndex = 37;
            buttonMod.Text = "mod";
            buttonMod.UseVisualStyleBackColor = false;
            buttonMod.Click += button_Op_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(561, 483);
            Controls.Add(buttonx3);
            Controls.Add(buttonLn);
            Controls.Add(buttonPower);
            Controls.Add(buttonEXP);
            Controls.Add(buttonMod);
            Controls.Add(buttonx2);
            Controls.Add(buttonLog);
            Controls.Add(buttonSquare);
            Controls.Add(buttonTan);
            Controls.Add(button24);
            Controls.Add(buttonPi);
            Controls.Add(buttonParentheses2);
            Controls.Add(buttonFactorial);
            Controls.Add(buttonCos);
            Controls.Add(button19);
            Controls.Add(buttonE);
            Controls.Add(buttonParentheses1);
            Controls.Add(button1x);
            Controls.Add(buttonSin);
            Controls.Add(buttonSinh);
            Controls.Add(buttonBack);
            Controls.Add(buttonClear);
            Controls.Add(buttonPercent);
            Controls.Add(buttonClearEntry);
            Controls.Add(buttonSlash);
            Controls.Add(button7);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(buttonStar);
            Controls.Add(button4);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(buttonPlus);
            Controls.Add(button1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textOutput);
            Controls.Add(buttonminus);
            Controls.Add(buttonDot);
            Controls.Add(buttonEqual);
            Controls.Add(button0);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Calculator";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button0;
        private Button buttonEqual;
        private Button buttonDot;
        private Button buttonminus;
        private TextBox textOutput;
        private Button buttonPlus;
        private Button button1;
        private Button button3;
        private Button button2;
        private Button buttonStar;
        private Button button4;
        private Button button6;
        private Button button5;
        private Button buttonSlash;
        private Button button7;
        private Button button9;
        private Button button8;
        private Button buttonBack;
        private Button buttonClear;
        private Button buttonPercent;
        private Button buttonClearEntry;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem standardToolStripMenuItem;
        private ToolStripMenuItem standardToolStripMenuItem1;
        private ToolStripMenuItem scientificToolStripMenuItem;
        private Button buttonE;
        private Button buttonParentheses1;
        private Button button1x;
        private Button buttonSin;
        private Button buttonSinh;
        private Button buttonPi;
        private Button buttonParentheses2;
        private Button buttonFactorial;
        private Button buttonCos;
        private Button button19;
        private Button buttonx2;
        private Button buttonLog;
        private Button buttonSquare;
        private Button buttonTan;
        private Button button24;
        private Button buttonx3;
        private Button buttonLn;
        private Button buttonPower;
        private Button buttonEXP;
        private Button buttonMod;
    }
}
