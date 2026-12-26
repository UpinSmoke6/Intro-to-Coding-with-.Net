namespace FeaturesFormApp
{
    public partial class Features : Form
    {
        public Features()
        {
            InitializeComponent();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            string strText = txtInput.Text;
            string strResults;

            if (String.IsNullOrWhiteSpace(strText))
            {
               lblResults.Text = "Please enter some text in the input box.";
            }
            else
            {
                strResults = "Thanks you Entered: " + strText + " ";
                strResults += "\nText Length: " + strText.Length;
                string query = strText.StartsWith("C#") ? "Does" : "Does not";
                strResults += "\nText " + query + " start with: \'C#\'";
                query = strText.EndsWith("steps") ? " Does" : "Does not";
                strResults += "\nText " + query + " end with: \'steps\'";
                query = strText.Contains("easy") ? " Does" : "Does not";
                strResults += "\nText " + query + " contain: \'easy\'";
                lblResults.Text = strResults;
            }
        }
    }
}
