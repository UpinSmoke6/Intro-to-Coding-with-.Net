namespace FeaturesFormApp
{
    partial class Features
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
            lblLabel1 = new Label();
            txtInput = new TextBox();
            btnTest = new Button();
            lblResults = new Label();
            SuspendLayout();
            // 
            // lblLabel1
            // 
            lblLabel1.AutoSize = true;
            lblLabel1.Location = new Point(12, 77);
            lblLabel1.Name = "lblLabel1";
            lblLabel1.Size = new Size(141, 25);
            lblLabel1.TabIndex = 0;
            lblLabel1.Text = "Please Enter Text";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(159, 74);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(150, 31);
            txtInput.TabIndex = 1;
            // 
            // btnTest
            // 
            btnTest.Location = new Point(12, 141);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(112, 34);
            btnTest.TabIndex = 2;
            btnTest.Text = "Test Text";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // lblResults
            // 
            lblResults.AutoSize = true;
            lblResults.Location = new Point(12, 256);
            lblResults.Name = "lblResults";
            lblResults.Size = new Size(0, 25);
            lblResults.TabIndex = 3;
            // 
            // Features
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResults);
            Controls.Add(btnTest);
            Controls.Add(txtInput);
            Controls.Add(lblLabel1);
            Name = "Features";
            Text = "Features";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLabel1;
        private TextBox txtInput;
        private Button btnTest;
        private Label lblResults;
    }
}
