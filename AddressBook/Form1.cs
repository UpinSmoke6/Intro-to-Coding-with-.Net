namespace AddressBook
{
    public partial class Form1 : Form
    {
        ListViewItem addressListItem;
        string path = "..\\addressNames.txt";
        int namecount = 0; // keep tracks of the number of names in the text file.
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ListViewItem addressListItem; // creates an instance of the ListViewItem class
            addressListItem = listViewB.Items.Add("Baker"); // adds last name to listviewB
            addressListItem.SubItems.Add("Terry"); // adds first name to listviewB
            addressListItem.SubItems.Add("507-396-4563"); // adds phone number to listviewB
            addressListItem = listViewB.Items.Add("Beker"); // adds last name to listviewB
            addressListItem.SubItems.Add("Jerry"); // adds first name to listviewB
            addressListItem.SubItems.Add("507-396-5673"); // adds phone number to listviewB
            populateBook(); // populates the address ListViewItems
            /*string path = "F:\\2026c#\\AddressBook\\bin\\Debug\\addressNames.txt"; // sets the path of the text file to be read
            string name; // creates a string variable to hold the last name
            string tab; // creates a string variable to hold the first letter of the last name
            if (File.Exists(path)) // checks if the file exists
            {
                string[] linesOfText = File.ReadAllLines(path); // reads all lines

                for (int i = 0; i < linesOfText.Length; i += 3)
                {
                    name = linesOfText[i]; // assigns the last name to Name 
                    tab = Convert.ToString(name[0]); // assigns the first letter of the last name to tabControl1
                    switch (tab)
                    {
                        case "A":
                            addressListItem = listViewA.Items.Add(linesOfText[i]); // adds last name to listviewA
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewA
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewA
                            break;
                        case "B":

                            addressListItem = listViewB.Items.Add(linesOfText[i]); // adds last name to listviewB
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewB
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewB
                            break;
                        case "C":
                            addressListItem = listViewC.Items.Add(linesOfText[i]); // adds last name to listviewC
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewC
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewC
                            break;
                        case "D":

                            addressListItem = listViewD.Items.Add(linesOfText[i]); // adds last name to listviewD
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewD
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewD
                            break;
                        case "E":

                            addressListItem = listViewE.Items.Add(linesOfText[i]); // adds last name to listviewE
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewE
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewE
                            break;
                        case "F":

                            addressListItem = listViewF.Items.Add(linesOfText[i]); // adds last name to listviewF
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewF
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewF
                            break;
                        case "G":

                            addressListItem = listViewG.Items.Add(linesOfText[i]); // adds last name to listviewG
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewG
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewG
                            break;
                        case "H":
                            addressListItem = listViewH.Items.Add(linesOfText[i]); // adds last name to listviewH
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewH
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewH
                            break;
                        case "I":
                            addressListItem = listViewI.Items.Add(linesOfText[i]); // adds last name to listviewI
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewI
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewI
                            break;
                        case "J":
                            addressListItem = listViewJ.Items.Add(linesOfText[i]); // adds last name to listviewJ
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewJ
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewJ
                            break;
                        case "K":
                            addressListItem = listViewK.Items.Add(linesOfText[i]); // adds last name to listviewK
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewK
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewK
                            break;
                        case "L":
                            addressListItem = listViewL.Items.Add(linesOfText[i]); // adds last name to listviewL
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewL
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewL
                            break;
                        case "M":
                            addressListItem = listViewM.Items.Add(linesOfText[i]); // adds last name to listviewM
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewM
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewM
                            break;
                        case "N":
                            addressListItem = listViewN.Items.Add(linesOfText[i]); // adds last name to listviewN
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewN
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewN
                            break;
                        case "O":
                            addressListItem = listViewO.Items.Add(linesOfText[i]); // adds last name to listviewO
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewO
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewO
                            break;
                        case "P":
                            addressListItem = listViewP.Items.Add(linesOfText[i]); // adds last name to listviewP
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewP
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewP
                            break;
                        case "Q":
                            addressListItem = listViewQ.Items.Add(linesOfText[i]); // adds last name to listviewQ
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewQ
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewQ
                            break;
                        case "R":
                            addressListItem = listViewR.Items.Add(linesOfText[i]); // adds last name to listviewR
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewR
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewR
                            break;
                        case "S":
                            addressListItem = listViewS.Items.Add(linesOfText[i]); // adds last name to listviewS
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewS
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewS
                            break;
                        case "T":
                            addressListItem = listViewT.Items.Add(linesOfText[i]); // adds last name to listviewT
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewT
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewT
                            break;
                        case "U":
                            addressListItem = listViewU.Items.Add(linesOfText[i]); // adds last name to listviewU
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewU
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewU
                            break;
                        case "V":
                            addressListItem = listViewV.Items.Add(linesOfText[i]); // adds last name to listviewV
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewV
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewV
                            break;
                        case "W":
                            addressListItem = listViewW.Items.Add(linesOfText[i]); // adds last name to listviewW
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewW
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewW
                            break;
                        case "X":
                            addressListItem = listViewX.Items.Add(linesOfText[i]); // adds last name to listviewX
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewX
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewX
                            break;
                        case "Y":
                            addressListItem = listViewY.Items.Add(linesOfText[i]); // adds last name to listviewY
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewY
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewY
                            break;
                        case "Z":
                            addressListItem = listViewZ.Items.Add(linesOfText[i]); // adds last name to listviewZ
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewZ
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewZ
                            break;
                    }
                }
            }
            else
            {
                MessageBox.Show("The file does not exist"); // displays a message box if "the file does not exist"
            }*/
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addUserForm = new AddUser(); // creates an instance of the AddUser form
            addUserForm.ShowDialog(); // show the adduserForm but it waits 
            populateBook();// shows the AddUser form
        }


        private void populateBook()
        {
            string name; // creates a string variable to hold the last name
            string tab; // creates a string variable to hold the first letter of the last name
            if (File.Exists(path)) // checks if the file exists
            {
                string[] linesOfText = File.ReadAllLines(path); // reads all lines

                for (int i = namecount; i < linesOfText.Length; i += 3)
                {
                    name = linesOfText[i]; // assigns the last name to Name 
                    tab = Convert.ToString(name[0]); // assigns the first letter of the last name to tabControl1
                    tab = tab.ToUpper(); // converts the first letter of the last name to uppercase
                    switch (tab)
                    {
                        case "A":
                            addressListItem = listViewA.Items.Add(linesOfText[i]); // adds last name to listviewA
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewA
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewA
                            break;
                        case "B":

                            addressListItem = listViewB.Items.Add(linesOfText[i]); // adds last name to listviewB
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewB
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewB
                            break;
                        case "C":
                            addressListItem = listViewC.Items.Add(linesOfText[i]); // adds last name to listviewC
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewC
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewC
                            break;
                        case "D":

                            addressListItem = listViewD.Items.Add(linesOfText[i]); // adds last name to listviewD
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewD
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewD
                            break;
                        case "E":

                            addressListItem = listViewE.Items.Add(linesOfText[i]); // adds last name to listviewE
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewE
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewE
                            break;
                        case "F":

                            addressListItem = listViewF.Items.Add(linesOfText[i]); // adds last name to listviewF
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewF
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewF
                            break;
                        case "G":

                            addressListItem = listViewG.Items.Add(linesOfText[i]); // adds last name to listviewG
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewG
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewG
                            break;
                        case "H":
                            addressListItem = listViewH.Items.Add(linesOfText[i]); // adds last name to listviewH
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewH
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewH
                            break;
                        case "I":
                            addressListItem = listViewI.Items.Add(linesOfText[i]); // adds last name to listviewI
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewI
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewI
                            break;
                        case "J":
                            addressListItem = listViewJ.Items.Add(linesOfText[i]); // adds last name to listviewJ
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewJ
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewJ
                            break;
                        case "K":
                            addressListItem = listViewK.Items.Add(linesOfText[i]); // adds last name to listviewK
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewK
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewK
                            break;
                        case "L":
                            addressListItem = listViewL.Items.Add(linesOfText[i]); // adds last name to listviewL
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewL
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewL
                            break;
                        case "M":
                            addressListItem = listViewM.Items.Add(linesOfText[i]); // adds last name to listviewM
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewM
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewM
                            break;
                        case "N":
                            addressListItem = listViewN.Items.Add(linesOfText[i]); // adds last name to listviewN
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewN
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewN
                            break;
                        case "O":
                            addressListItem = listViewO.Items.Add(linesOfText[i]); // adds last name to listviewO
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewO
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewO
                            break;
                        case "P":
                            addressListItem = listViewP.Items.Add(linesOfText[i]); // adds last name to listviewP
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewP
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewP
                            break;
                        case "Q":
                            addressListItem = listViewQ.Items.Add(linesOfText[i]); // adds last name to listviewQ
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewQ
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewQ
                            break;
                        case "R":
                            addressListItem = listViewR.Items.Add(linesOfText[i]); // adds last name to listviewR
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewR
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewR
                            break;
                        case "S":
                            addressListItem = listViewS.Items.Add(linesOfText[i]); // adds last name to listviewS
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewS
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewS
                            break;
                        case "T":
                            addressListItem = listViewT.Items.Add(linesOfText[i]); // adds last name to listviewT
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewT
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewT
                            break;
                        case "U":
                            addressListItem = listViewU.Items.Add(linesOfText[i]); // adds last name to listviewU
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewU
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewU
                            break;
                        case "V":
                            addressListItem = listViewV.Items.Add(linesOfText[i]); // adds last name to listviewV
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewV
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewV
                            break;
                        case "W":
                            addressListItem = listViewW.Items.Add(linesOfText[i]); // adds last name to listviewW
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewW
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewW
                            break;
                        case "X":
                            addressListItem = listViewX.Items.Add(linesOfText[i]); // adds last name to listviewX
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewX
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewX
                            break;
                        case "Y":
                            addressListItem = listViewY.Items.Add(linesOfText[i]); // adds last name to listviewY
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewY
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewY
                            break;
                        case "Z":
                            addressListItem = listViewZ.Items.Add(linesOfText[i]); // adds last name to listviewZ
                            addressListItem.SubItems.Add(linesOfText[i + 1]); // adds first name to listviewZ
                            addressListItem.SubItems.Add(linesOfText[i + 2]); // adds phone number to listviewZ
                            break;
                    }
                } namecount = linesOfText.Length; // updates the namecount the number of lines in the text file
            }
            else
            {
                MessageBox.Show("The file does not exist"); // displays a message box if "the file does not exist"
            }
        }
    }
}
