namespace AddressBook
{
    partial class AddUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtFirst = new TextBox();
            txtLast = new TextBox();
            txtPhone = new TextBox();
            btnAddContact = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 43);
            label1.Name = "label1";
            label1.Size = new Size(97, 25);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(42, 112);
            label2.Name = "label2";
            label2.Size = new Size(95, 25);
            label2.TabIndex = 1;
            label2.Text = "Last Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 176);
            label3.Name = "label3";
            label3.Size = new Size(132, 25);
            label3.TabIndex = 2;
            label3.Text = "Phone Number";
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(264, 37);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(150, 31);
            txtFirst.TabIndex = 3;
            // 
            // txtLast
            // 
            txtLast.Location = new Point(264, 106);
            txtLast.Name = "txtLast";
            txtLast.Size = new Size(150, 31);
            txtLast.TabIndex = 4;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(264, 170);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(150, 31);
            txtPhone.TabIndex = 5;
            // 
            // btnAddContact
            // 
            btnAddContact.Location = new Point(120, 265);
            btnAddContact.Name = "btnAddContact";
            btnAddContact.Size = new Size(221, 34);
            btnAddContact.TabIndex = 6;
            btnAddContact.Text = "Add Contact";
            btnAddContact.UseVisualStyleBackColor = true;
            btnAddContact.Click += btnAddContact_Click;
            // 
            // AddUser
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 325);
            Controls.Add(btnAddContact);
            Controls.Add(txtPhone);
            Controls.Add(txtLast);
            Controls.Add(txtFirst);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddUser";
            Text = "AddUser";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtFirst;
        private TextBox txtLast;
        private TextBox txtPhone;
        private Button btnAddContact;
    }
}