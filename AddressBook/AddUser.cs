using System.Globalization;

namespace AddressBook
{
    public partial class AddUser : Form
    {
        string path = "F:\\2026c#\\AddressBook\\bin\\Debug\\addressNames.txt";
        public AddUser()
        {
            InitializeComponent();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
        
            if (String.IsNullOrEmpty(txtFirst.Text) || String.IsNullOrEmpty(txtLast.Text) || String.IsNullOrEmpty(txtPhone.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                txtFirst.Focus();
                return;
            }
            string newcontact;
            string newcontact1;
                        
            newcontact1 = "\n" + txtFirst.Text + "\n" + txtLast.Text + "\n" + txtPhone.Text;
            TextInfo myTI = new CultureInfo("en-US", false).TextInfo; // defines that we are using English as our language.
            newcontact = myTI.ToTitleCase(newcontact1); // converts the first letter of each word to uppercase

            if (File.Exists(path))
            {
                File.AppendAllText(path, newcontact);
            }
            else
            {
                File.WriteAllText(path, newcontact);
            }
        }
    }
}
