namespace DereksPizzaRia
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
            txtName = new TextBox();
            chkNew = new CheckBox();
            groupBox1 = new GroupBox();
            radLarge = new RadioButton();
            radMedium = new RadioButton();
            radSmall = new RadioButton();
            groupBox2 = new GroupBox();
            chkAnchovies = new CheckBox();
            chkMushrooms = new CheckBox();
            chkOnions = new CheckBox();
            chkSausage = new CheckBox();
            chkPepperoni = new CheckBox();
            chkCheese = new CheckBox();
            label3 = new Label();
            lstSides = new ListBox();
            label4 = new Label();
            cboDelivery = new ComboBox();
            btnOrder = new Button();
            label5 = new Label();
            txtOrder = new TextBox();
            btnClass = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 24F);
            label1.Location = new Point(183, 9);
            label1.Name = "label1";
            label1.Size = new Size(444, 57);
            label1.TabIndex = 0;
            label1.Text = "Derek's PizzaRia";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 135);
            label2.Name = "label2";
            label2.Size = new Size(59, 25);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(168, 132);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 2;
            // 
            // chkNew
            // 
            chkNew.AutoSize = true;
            chkNew.Location = new Point(407, 135);
            chkNew.Name = "chkNew";
            chkNew.Size = new Size(113, 29);
            chkNew.TabIndex = 3;
            chkNew.Text = "New User";
            chkNew.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radLarge);
            groupBox1.Controls.Add(radMedium);
            groupBox1.Controls.Add(radSmall);
            groupBox1.Location = new Point(44, 185);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(300, 235);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select Pizza Size:";
            // 
            // radLarge
            // 
            radLarge.AutoSize = true;
            radLarge.Location = new Point(11, 131);
            radLarge.Name = "radLarge";
            radLarge.Size = new Size(80, 29);
            radLarge.TabIndex = 2;
            radLarge.TabStop = true;
            radLarge.Text = "Large";
            radLarge.UseVisualStyleBackColor = true;
            // 
            // radMedium
            // 
            radMedium.AutoSize = true;
            radMedium.Location = new Point(11, 86);
            radMedium.Name = "radMedium";
            radMedium.Size = new Size(103, 29);
            radMedium.TabIndex = 1;
            radMedium.TabStop = true;
            radMedium.Text = "Medium";
            radMedium.UseVisualStyleBackColor = true;
            // 
            // radSmall
            // 
            radSmall.AutoSize = true;
            radSmall.Location = new Point(11, 42);
            radSmall.Name = "radSmall";
            radSmall.Size = new Size(80, 29);
            radSmall.TabIndex = 0;
            radSmall.TabStop = true;
            radSmall.Text = "Small";
            radSmall.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkAnchovies);
            groupBox2.Controls.Add(chkMushrooms);
            groupBox2.Controls.Add(chkOnions);
            groupBox2.Controls.Add(chkSausage);
            groupBox2.Controls.Add(chkPepperoni);
            groupBox2.Controls.Add(chkCheese);
            groupBox2.Location = new Point(379, 185);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(378, 225);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Choose Your Toppings:";
            // 
            // chkAnchovies
            // 
            chkAnchovies.AutoSize = true;
            chkAnchovies.Location = new Point(242, 164);
            chkAnchovies.Name = "chkAnchovies";
            chkAnchovies.Size = new Size(119, 29);
            chkAnchovies.TabIndex = 5;
            chkAnchovies.Text = "Anchovies";
            chkAnchovies.UseVisualStyleBackColor = true;
            // 
            // chkMushrooms
            // 
            chkMushrooms.AutoSize = true;
            chkMushrooms.Location = new Point(242, 122);
            chkMushrooms.Name = "chkMushrooms";
            chkMushrooms.Size = new Size(134, 29);
            chkMushrooms.TabIndex = 4;
            chkMushrooms.Text = "Mushrooms";
            chkMushrooms.UseVisualStyleBackColor = true;
            // 
            // chkOnions
            // 
            chkOnions.AutoSize = true;
            chkOnions.Location = new Point(242, 77);
            chkOnions.Name = "chkOnions";
            chkOnions.Size = new Size(95, 29);
            chkOnions.TabIndex = 3;
            chkOnions.Text = "Onions";
            chkOnions.UseVisualStyleBackColor = true;
            // 
            // chkSausage
            // 
            chkSausage.AutoSize = true;
            chkSausage.Location = new Point(11, 164);
            chkSausage.Name = "chkSausage";
            chkSausage.Size = new Size(104, 29);
            chkSausage.TabIndex = 2;
            chkSausage.Text = "Sausage";
            chkSausage.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            chkPepperoni.AutoSize = true;
            chkPepperoni.Location = new Point(11, 122);
            chkPepperoni.Name = "chkPepperoni";
            chkPepperoni.Size = new Size(118, 29);
            chkPepperoni.TabIndex = 1;
            chkPepperoni.Text = "Pepperoni";
            chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkCheese
            // 
            chkCheese.AutoSize = true;
            chkCheese.Location = new Point(11, 76);
            chkCheese.Name = "chkCheese";
            chkCheese.Size = new Size(137, 29);
            chkCheese.TabIndex = 0;
            chkCheese.Text = "Extra Cheese";
            chkCheese.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 463);
            label3.Name = "label3";
            label3.Size = new Size(129, 25);
            label3.TabIndex = 6;
            label3.Text = "Choose a Side:";
            // 
            // lstSides
            // 
            lstSides.FormattingEnabled = true;
            lstSides.Items.AddRange(new object[] { "Onion Rings", "Garlic Bread", "Pitful Potatoes" });
            lstSides.Location = new Point(44, 501);
            lstSides.Name = "lstSides";
            lstSides.Size = new Size(180, 79);
            lstSides.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(379, 463);
            label4.Name = "label4";
            label4.Size = new Size(148, 25);
            label4.TabIndex = 8;
            label4.Text = "Delivery Options:";
            // 
            // cboDelivery
            // 
            cboDelivery.FormattingEnabled = true;
            cboDelivery.Location = new Point(379, 501);
            cboDelivery.Name = "cboDelivery";
            cboDelivery.Size = new Size(376, 33);
            cboDelivery.TabIndex = 9;
            // 
            // btnOrder
            // 
            btnOrder.Location = new Point(466, 540);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(197, 34);
            btnOrder.TabIndex = 10;
            btnOrder.Text = "Place Your Order!";
            btnOrder.UseVisualStyleBackColor = true;
            btnOrder.Click += btnOrder_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 674);
            label5.Name = "label5";
            label5.Size = new Size(143, 25);
            label5.TabIndex = 11;
            label5.Text = "Order Summary:";
            // 
            // txtOrder
            // 
            txtOrder.Enabled = false;
            txtOrder.Location = new Point(44, 717);
            txtOrder.Multiline = true;
            txtOrder.Name = "txtOrder";
            txtOrder.ReadOnly = true;
            txtOrder.ScrollBars = ScrollBars.Vertical;
            txtOrder.Size = new Size(711, 175);
            txtOrder.TabIndex = 12;
            // 
            // btnClass
            // 
            btnClass.Location = new Point(466, 595);
            btnClass.Name = "btnClass";
            btnClass.Size = new Size(197, 34);
            btnClass.TabIndex = 13;
            btnClass.Text = "Test Class";
            btnClass.UseVisualStyleBackColor = true;
            btnClass.Click += btnClass_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 922);
            Controls.Add(btnClass);
            Controls.Add(txtOrder);
            Controls.Add(label5);
            Controls.Add(btnOrder);
            Controls.Add(cboDelivery);
            Controls.Add(label4);
            Controls.Add(lstSides);
            Controls.Add(label3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(chkNew);
            Controls.Add(txtName);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "PizzaRia";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtName;
        private CheckBox chkNew;
        private GroupBox groupBox1;
        private RadioButton radLarge;
        private RadioButton radMedium;
        private RadioButton radSmall;
        private GroupBox groupBox2;
        private CheckBox chkAnchovies;
        private CheckBox chkMushrooms;
        private CheckBox chkOnions;
        private CheckBox chkSausage;
        private CheckBox chkPepperoni;
        private CheckBox chkCheese;
        private Label label3;
        private ListBox lstSides;
        private Label label4;
        private ComboBox cboDelivery;
        private Button btnOrder;
        private Label label5;
        private TextBox txtOrder;
        private Button btnClass;
    }
}
