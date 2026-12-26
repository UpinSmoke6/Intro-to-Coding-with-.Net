namespace StringTester
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;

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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            lblFirstLetter = new Label();
            lblLastLetter = new Label();
            lblLength = new Label();
            lblFirstWord = new Label();
            lblLastWord = new Label();
            label12 = new Label();
            txtTest = new TextBox();
            btnTestString = new Button();
            btnPeriod = new Button();
            lbl7 = new Label();
            lbl8 = new Label();
            lblSecondWord = new Label();
            lblReverse = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(121, 29);
            label1.Name = "label1";
            label1.Size = new Size(108, 25);
            label1.TabIndex = 0;
            label1.Text = "String Tester";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 112);
            label2.Name = "label2";
            label2.Size = new Size(85, 25);
            label2.TabIndex = 1;
            label2.Text = "1st letter:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 145);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 2;
            label3.Text = "Last letter:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 178);
            label4.Name = "label4";
            label4.Size = new Size(70, 25);
            label4.TabIndex = 3;
            label4.Text = "Length:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 211);
            label5.Name = "label5";
            label5.Size = new Size(86, 25);
            label5.TabIndex = 4;
            label5.Text = "1st word:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 244);
            label6.Name = "label6";
            label6.Size = new Size(93, 25);
            label6.TabIndex = 5;
            label6.Text = "Last word:";
            // 
            // lblFirstLetter
            // 
            lblFirstLetter.AutoSize = true;
            lblFirstLetter.BorderStyle = BorderStyle.Fixed3D;
            lblFirstLetter.Location = new Point(199, 111);
            lblFirstLetter.MinimumSize = new Size(50, 0);
            lblFirstLetter.Name = "lblFirstLetter";
            lblFirstLetter.Size = new Size(50, 27);
            lblFirstLetter.TabIndex = 6;
            // 
            // lblLastLetter
            // 
            lblLastLetter.AutoSize = true;
            lblLastLetter.BorderStyle = BorderStyle.Fixed3D;
            lblLastLetter.Location = new Point(199, 145);
            lblLastLetter.MinimumSize = new Size(50, 0);
            lblLastLetter.Name = "lblLastLetter";
            lblLastLetter.Size = new Size(50, 27);
            lblLastLetter.TabIndex = 7;
            // 
            // lblLength
            // 
            lblLength.AutoSize = true;
            lblLength.BorderStyle = BorderStyle.Fixed3D;
            lblLength.Location = new Point(199, 179);
            lblLength.MinimumSize = new Size(50, 0);
            lblLength.Name = "lblLength";
            lblLength.Size = new Size(50, 27);
            lblLength.TabIndex = 8;
            // 
            // lblFirstWord
            // 
            lblFirstWord.AutoSize = true;
            lblFirstWord.BorderStyle = BorderStyle.Fixed3D;
            lblFirstWord.Location = new Point(199, 213);
            lblFirstWord.MinimumSize = new Size(50, 0);
            lblFirstWord.Name = "lblFirstWord";
            lblFirstWord.Size = new Size(50, 27);
            lblFirstWord.TabIndex = 9;
            // 
            // lblLastWord
            // 
            lblLastWord.AutoSize = true;
            lblLastWord.BorderStyle = BorderStyle.Fixed3D;
            lblLastWord.Location = new Point(199, 247);
            lblLastWord.MinimumSize = new Size(50, 0);
            lblLastWord.Name = "lblLastWord";
            lblLastWord.Size = new Size(50, 27);
            lblLastWord.TabIndex = 10;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(76, 357);
            label12.Name = "label12";
            label12.Size = new Size(173, 25);
            label12.TabIndex = 11;
            label12.Text = "Type to test a string:";
            label12.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTest
            // 
            txtTest.Location = new Point(58, 385);
            txtTest.Name = "txtTest";
            txtTest.Size = new Size(236, 31);
            txtTest.TabIndex = 12;
            // 
            // btnTestString
            // 
            btnTestString.Location = new Point(15, 485);
            btnTestString.Name = "btnTestString";
            btnTestString.Size = new Size(112, 34);
            btnTestString.TabIndex = 13;
            btnTestString.Text = "Test String";
            btnTestString.UseVisualStyleBackColor = true;
            btnTestString.Click += btnTestString_Click;
            // 
            // btnPeriod
            // 
            btnPeriod.Location = new Point(199, 485);
            btnPeriod.Name = "btnPeriod";
            btnPeriod.Size = new Size(112, 66);
            btnPeriod.TabIndex = 14;
            btnPeriod.Text = "Check for a period";
            btnPeriod.UseVisualStyleBackColor = true;
            btnPeriod.Click += btnPeriod_Click;
            // 
            // lbl7
            // 
            lbl7.Location = new Point(0, 0);
            lbl7.Name = "lbl7";
            lbl7.Size = new Size(100, 23);
            lbl7.TabIndex = 19;
            // 
            // lbl8
            // 
            lbl8.AutoSize = true;
            lbl8.Location = new Point(46, 325);
            lbl8.Name = "lbl8";
            lbl8.Size = new Size(127, 25);
            lbl8.TabIndex = 16;
            lbl8.Text = "Reverse Order:";
            // 
            // lblSecondWord
            // 
            lblSecondWord.AutoSize = true;
            lblSecondWord.BorderStyle = BorderStyle.Fixed3D;
            lblSecondWord.Location = new Point(191, 300);
            lblSecondWord.MinimumSize = new Size(50, 0);
            lblSecondWord.Name = "lblSecondWord";
            lblSecondWord.Size = new Size(50, 27);
            lblSecondWord.TabIndex = 17;
            // 
            // lblReverse
            // 
            lblReverse.AutoSize = true;
            lblReverse.BorderStyle = BorderStyle.Fixed3D;
            lblReverse.Location = new Point(190, 325);
            lblReverse.MinimumSize = new Size(50, 0);
            lblReverse.Name = "lblReverse";
            lblReverse.Size = new Size(50, 27);
            lblReverse.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(46, 300);
            label7.Name = "label7";
            label7.Size = new Size(124, 25);
            label7.TabIndex = 20;
            label7.Text = "Second Word:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 580);
            Controls.Add(label7);
            Controls.Add(lblReverse);
            Controls.Add(lblSecondWord);
            Controls.Add(lbl8);
            Controls.Add(lbl7);
            Controls.Add(btnPeriod);
            Controls.Add(btnTestString);
            Controls.Add(txtTest);
            Controls.Add(label12);
            Controls.Add(lblLastWord);
            Controls.Add(lblFirstWord);
            Controls.Add(lblLength);
            Controls.Add(lblLastLetter);
            Controls.Add(lblFirstLetter);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "String Tester";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lblFirstLetter;
        private Label lblLastLetter;
        private Label lblLength;
        private Label lblFirstWord;
        private Label lblLastWord;
        private Label label12;
        private TextBox txtTest;
        private Button btnTestString;
        private Button btnPeriod;
        private Label lbl7;
        private Label lbl8;
        private Label label9;
        private Label label10;
        private Label lblSecondWord;
        private Label lblReverse;
        private Label label7;
    }
}
