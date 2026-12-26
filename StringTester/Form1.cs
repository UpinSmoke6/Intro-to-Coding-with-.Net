
namespace StringTester
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTestString_Click(object sender, EventArgs e)
        {
            string strString; // holds a string in memory that user inputs
            int i = 0;

            if (String.IsNullOrWhiteSpace(txtTest.Text)) // if nothing is typed in the text box, display a message box to the user
            {
                MessageBox.Show("Please enter a string to test.");

            }
            else
            {
                strString = txtTest.Text; // Text from textbox to variable.
                strString = strString.Trim(); // remove leading and trailing whitespace from the string

                char[] charArray = strString.ToCharArray();
                lblFirstLetter.Text = Convert.ToString(charArray[0]); // display the first letter of the string
                lblLastLetter.Text = Convert.ToString(charArray[charArray.Length - 1]); // display the last letter of the string
                lblLength.Text = Convert.ToString(strString.Length); // display the length of the string

                String[] stringArray = strString.Split(); // split the string into an array of words based on whitespace within parantheses () ('s') splits at "s".
                lblFirstWord.Text = stringArray[0]; // display the first word of the string
                lblLastWord.Text = stringArray[stringArray.Length - 1]; // display the last word of the string
                lblSecondWord.Text = stringArray[stringArray.Length - 2]; // displays the second to the last word.
                
                for (i = stringArray.Length - 1; i >= 0; i--)
                {

                    lblReverse.Text += stringArray[i] + " "; // display the string in reverse order
                }
                


                //lblFirstLetter.Text = strString.Substring(0, 1); // display the first letter of the string
                //lblLastLetter.Text = strString.Substring(strString.Length - 1, 1); // display the last letter of the string

            }  

        }

        private void btnPeriod_Click(object sender, EventArgs e)
        {
            string strString = txtTest.Text; // Text from textbox to variable.

            if (String.IsNullOrWhiteSpace(strString))
            {
                MessageBox.Show("No String!");
                return;
            }

            if (!strString.EndsWith('.'))
            {
                txtTest.Text = strString + "."; // add a period to the end of the string if it doesn't already have one
            }
            else
            {
                txtTest.Text = strString.Substring(0, strString.Length - 1);
            }
        }
    }
}
