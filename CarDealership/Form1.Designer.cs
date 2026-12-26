namespace CarDealership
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
            label1 = new Label();
            label2 = new Label();
            lstColor = new ListBox();
            groupBox1 = new GroupBox();
            rad24L = new RadioButton();
            rad35L = new RadioButton();
            rad38L = new RadioButton();
            groupBox2 = new GroupBox();
            chkDVD = new CheckBox();
            chkInterior = new CheckBox();
            chkHeated = new CheckBox();
            chkSideBags = new CheckBox();
            chkABS = new CheckBox();
            chkAC = new CheckBox();
            chkCD = new CheckBox();
            groupBox3 = new GroupBox();
            radFinancing = new RadioButton();
            radLease = new RadioButton();
            radCash = new RadioButton();
            txtOrder = new TextBox();
            label3 = new Label();
            btnOrder = new Button();
            btnClass = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 24F);
            label1.Location = new Point(190, 26);
            label1.Name = "label1";
            label1.Size = new Size(414, 57);
            label1.TabIndex = 0;
            label1.Text = "Derek's Car Dealership";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(52, 102);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 1;
            label2.Text = "Color:";
            // 
            // lstColor
            // 
            lstColor.FormattingEnabled = true;
            lstColor.Items.AddRange(new object[] { "Blue", "Green", "Red", "Oragne", "Yellow", "Indigo", "Violet", "Black", "White", "Gray", "Brown" });
            lstColor.Location = new Point(113, 102);
            lstColor.Name = "lstColor";
            lstColor.Size = new Size(180, 79);
            lstColor.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rad24L);
            groupBox1.Controls.Add(rad35L);
            groupBox1.Controls.Add(rad38L);
            groupBox1.Location = new Point(313, 102);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(207, 166);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select Engine Type:";
            // 
            // rad24L
            // 
            rad24L.AutoSize = true;
            rad24L.Location = new Point(16, 30);
            rad24L.Name = "rad24L";
            rad24L.Size = new Size(69, 29);
            rad24L.TabIndex = 2;
            rad24L.TabStop = true;
            rad24L.Text = "2.4L";
            rad24L.UseVisualStyleBackColor = true;
            // 
            // rad35L
            // 
            rad35L.AutoSize = true;
            rad35L.Location = new Point(16, 67);
            rad35L.Name = "rad35L";
            rad35L.Size = new Size(69, 29);
            rad35L.TabIndex = 1;
            rad35L.TabStop = true;
            rad35L.Text = "3.5L";
            rad35L.UseVisualStyleBackColor = true;
            // 
            // rad38L
            // 
            rad38L.AutoSize = true;
            rad38L.Location = new Point(16, 104);
            rad38L.Name = "rad38L";
            rad38L.Size = new Size(69, 29);
            rad38L.TabIndex = 0;
            rad38L.TabStop = true;
            rad38L.Text = "3.8L";
            rad38L.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkDVD);
            groupBox2.Controls.Add(chkInterior);
            groupBox2.Controls.Add(chkHeated);
            groupBox2.Controls.Add(chkSideBags);
            groupBox2.Controls.Add(chkABS);
            groupBox2.Controls.Add(chkAC);
            groupBox2.Controls.Add(chkCD);
            groupBox2.Location = new Point(549, 102);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(220, 253);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Accessories:";
            // 
            // chkDVD
            // 
            chkDVD.AutoSize = true;
            chkDVD.Location = new Point(18, 204);
            chkDVD.Name = "chkDVD";
            chkDVD.Size = new Size(137, 29);
            chkDVD.TabIndex = 6;
            chkDVD.Text = "DVD System";
            chkDVD.UseVisualStyleBackColor = true;
            // 
            // chkInterior
            // 
            chkInterior.AutoSize = true;
            chkInterior.Location = new Point(18, 175);
            chkInterior.Name = "chkInterior";
            chkInterior.Size = new Size(157, 29);
            chkInterior.TabIndex = 5;
            chkInterior.Text = "Leather Interior";
            chkInterior.UseVisualStyleBackColor = true;
            // 
            // chkHeated
            // 
            chkHeated.AutoSize = true;
            chkHeated.Location = new Point(18, 146);
            chkHeated.Name = "chkHeated";
            chkHeated.Size = new Size(142, 29);
            chkHeated.TabIndex = 4;
            chkHeated.Text = "Heated Seats";
            chkHeated.UseVisualStyleBackColor = true;
            // 
            // chkSideBags
            // 
            chkSideBags.AutoSize = true;
            chkSideBags.Location = new Point(18, 117);
            chkSideBags.Name = "chkSideBags";
            chkSideBags.Size = new Size(142, 29);
            chkSideBags.TabIndex = 3;
            chkSideBags.Text = "Side Air Bags";
            chkSideBags.UseVisualStyleBackColor = true;
            // 
            // chkABS
            // 
            chkABS.AutoSize = true;
            chkABS.Location = new Point(18, 88);
            chkABS.Name = "chkABS";
            chkABS.Size = new Size(167, 29);
            chkABS.TabIndex = 2;
            chkABS.Text = "Anti Lock Brakes";
            chkABS.UseVisualStyleBackColor = true;
            // 
            // chkAC
            // 
            chkAC.AutoSize = true;
            chkAC.Location = new Point(18, 59);
            chkAC.Name = "chkAC";
            chkAC.Size = new Size(168, 29);
            chkAC.TabIndex = 1;
            chkAC.Text = "Air Conditioning";
            chkAC.UseVisualStyleBackColor = true;
            // 
            // chkCD
            // 
            chkCD.AutoSize = true;
            chkCD.Location = new Point(18, 30);
            chkCD.Name = "chkCD";
            chkCD.Size = new Size(114, 29);
            chkCD.TabIndex = 0;
            chkCD.Text = "CD Player";
            chkCD.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(radFinancing);
            groupBox3.Controls.Add(radLease);
            groupBox3.Controls.Add(radCash);
            groupBox3.Location = new Point(795, 118);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(174, 150);
            groupBox3.TabIndex = 5;
            groupBox3.TabStop = false;
            groupBox3.Text = "Payment Method:";
            // 
            // radFinancing
            // 
            radFinancing.AutoSize = true;
            radFinancing.Location = new Point(17, 108);
            radFinancing.Name = "radFinancing";
            radFinancing.Size = new Size(112, 29);
            radFinancing.TabIndex = 2;
            radFinancing.TabStop = true;
            radFinancing.Text = "Financing";
            radFinancing.UseVisualStyleBackColor = true;
            // 
            // radLease
            // 
            radLease.AutoSize = true;
            radLease.Location = new Point(17, 71);
            radLease.Name = "radLease";
            radLease.Size = new Size(80, 29);
            radLease.TabIndex = 1;
            radLease.TabStop = true;
            radLease.Text = "Lease";
            radLease.UseVisualStyleBackColor = true;
            // 
            // radCash
            // 
            radCash.AutoSize = true;
            radCash.Location = new Point(17, 34);
            radCash.Name = "radCash";
            radCash.Size = new Size(75, 29);
            radCash.TabIndex = 0;
            radCash.TabStop = true;
            radCash.Text = "Cash";
            radCash.UseVisualStyleBackColor = true;
            // 
            // txtOrder
            // 
            txtOrder.Location = new Point(113, 425);
            txtOrder.Multiline = true;
            txtOrder.Name = "txtOrder";
            txtOrder.ReadOnly = true;
            txtOrder.Size = new Size(856, 234);
            txtOrder.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 425);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 7;
            label3.Text = "Summary:";
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(408, 738);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(211, 34);
            btnOrder.TabIndex = 8;
            btnOrder.Text = "Place Order!";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            // 
            // btnClass
            // 
            btnClass.Location = new Point(460, 778);
            btnClass.Name = "btnClass";
            btnClass.Size = new Size(112, 34);
            btnClass.TabIndex = 9;
            btnClass.Text = "Test Class";
            btnClass.UseVisualStyleBackColor = true;
            btnClass.Click += btnClass_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(999, 831);
            Controls.Add(btnClass);
            Controls.Add(btnOrder);
            Controls.Add(label3);
            Controls.Add(txtOrder);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lstColor);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "CarDealership";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ListBox lstColor;
        private GroupBox groupBox1;
        private RadioButton rad24L;
        private RadioButton rad35L;
        private RadioButton rad38L;
        private GroupBox groupBox2;
        private CheckBox chkDVD;
        private CheckBox chkInterior;
        private CheckBox chkHeated;
        private CheckBox chkSideBags;
        private CheckBox chkABS;
        private CheckBox chkAC;
        private CheckBox chkCD;
        private GroupBox groupBox3;
        private RadioButton radFinancing;
        private RadioButton radLease;
        private RadioButton radCash;
        private TextBox txtOrder;
        private Label label3;
        private Button btnOrder;
        private Button btnClass;
    }
}
