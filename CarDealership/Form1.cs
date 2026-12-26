namespace CarDealership
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            string strOrder; // Holds order's details

            if (lstColor.SelectedIndex == -1) // If no color is selected
            {
                MessageBox.Show("Please select a color.");
                return;
            }
            else if (lstColor.SelectedIndex == 0)   // Selects a colors to display in txtOrder.
            {
                strOrder = "You ordered a blue car.";
            }
            else if (lstColor.SelectedIndex == 1)
            {
                strOrder = "You ordered a green car.";
            }
            else if (lstColor.SelectedIndex == 2)
            {
                strOrder = "You ordered a red car.";
            }
            else if (lstColor.SelectedIndex == 3)
            {
                strOrder = "You ordered a orange car.";
            }
            else if (lstColor.SelectedIndex == 4)
            {
                strOrder = "You ordered a yellow car.";
            }
            else if (lstColor.SelectedIndex == 5)
            {
                strOrder = "You ordered a Indigo car.";
            }
            else if (lstColor.SelectedIndex == 6)
            {
                strOrder = "You ordered a Violet car.";
            }
            else if (lstColor.SelectedIndex == 7)
            {
                strOrder = "You ordered a black car.";
            }
            else if (lstColor.SelectedIndex == 8)
            {
                strOrder = "You ordered a white car.";
            }
            else if (lstColor.SelectedIndex == 9)
            {
                strOrder = "You ordered a gray car.";
            }
            else
            {
                strOrder = "You ordered a brown car.";
            }

            // Display Engine type in txtOrder.

            if (rad24L.Checked) // If 2.4L engine is selected
            {
                strOrder += "\n with a 2.4L engine.";
            }
            else if (rad35L.Checked) // If 3.5L engine is selected
            {
                strOrder += "\n with a 3.5L engine.";
            }
            else if (rad38L.Checked) // If 3.8L engine is selected
            {
                strOrder += "\n with a 3.8L engine.";
            }
            else // If no engine is selected
            {
                MessageBox.Show("Please select an engine type.");
                return;
            }

            // Display Accessories in txtOrder.

            if (chkCD.Checked) // If CD player is selected
            {
                strOrder += "\nPlus ordered a CD player.";
            }
            if (chkAC.Checked)
            {
                strOrder += "\nPlus ordered an air conditioner.";
            }
            if (chkABS.Checked)
            {
                strOrder += "\nPlus ordered an anti-lock braking system.";
            }
            if (chkSideBags.Checked)
            {
                strOrder += "\nPlus ordered side bags.";
            }
            if (chkHeated.Checked)
            {
                strOrder += "\nPlus ordered heated seats.";
            }
            if (chkInterior.Checked)
            {
                strOrder += "\nPlus ordered an interior package.";
            }
            if (chkDVD.Checked)
            {
                strOrder += "\nPlus ordered a DVD player.";
            }

            // Display Payment Method in txtOrder.
            if (radCash.Checked) // If cash is selected
            {
                strOrder += "\nPayment method: Cash.";
            }
            else if (radLease.Checked) // If lease is selected
            {
                strOrder += "\nPayment method: Lease.";
            }
            else if (radFinancing.Checked) // If finance is selected
            {
                strOrder += "\nPayment method: Finance.";
            }
            else
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            txtOrder.Text = strOrder;


        }

        private void btnClass_Click(object sender, EventArgs e)
        {

            // use the clsCar class to set and get the color of the car
            clsCar myCar = new clsCar();

            // Set the color of the car using the setter method
            if (lstColor.SelectedIndex == -1) // If no color is selected
            {
                MessageBox.Show("Please select a color.");
                return;
            }
            else if (lstColor.SelectedIndex == 0)   // Selects a colors to display in txtOrder.
            {
                myCar.Color = "You ordered a blue car ";
            }
            else if (lstColor.SelectedIndex == 1)
            {
                myCar.Color = "You ordered a green car ";
            }
            else if (lstColor.SelectedIndex == 2)
            {
                myCar.Color = "You ordered a red car ";
            }
            else if (lstColor.SelectedIndex == 3)
            {
                myCar.Color = "You ordered a orange car ";
            }
            else if (lstColor.SelectedIndex == 4)
            {
                myCar.Color = "You ordered a yellow car ";
            }
            else if (lstColor.SelectedIndex == 5)
            {
                myCar.Color = "You ordered a indigo car ";
            }
            else if (lstColor.SelectedIndex == 6)
            {
                myCar.Color = "You ordered a violet car ";
            }
            else if (lstColor.SelectedIndex == 7)
            {
                myCar.Color = "You ordered a black car ";
            }
            else if (lstColor.SelectedIndex == 8)
            {
                myCar.Color = "You ordered a white car ";
            }
            else if (lstColor.SelectedIndex == 9)
            {
                myCar.Color = "You ordered a gray car ";
            }
            else
            {
                myCar.Color = "You ordered a brown car ";
            }

            //Engine Type selection
            if (rad24L.Checked) // If 2.4L engine is selected
            {
                myCar.EngineType = "\n with a 2.4L engine.";
            }
            else if (rad35L.Checked) // If 3.5L engine is selected
            {
                myCar.EngineType = "\n with a 3.5L engine.";
            }
            else if (rad38L.Checked) // If 3.8L engine is selected
            {
                myCar.EngineType = "\n with a 3.8L engine.";
            }
            else // If no engine is selected
            {
                MessageBox.Show("Please select an engine type.");
                return;
            }

            // Display Accessories in txtOrder.
            if (chkCD.Checked) // If CD player is selected
            {
                myCar.Accessory += "\nplus ordered a CD player.";
            }
            if (chkAC.Checked)
            {
                myCar.Accessory += "\nplus ordered an air conditioner.";
            }
            if (chkABS.Checked)
            {
                myCar.Accessory += "\nplus ordered an anti-lock braking system.";
            }
            if (chkSideBags.Checked)
            {
                myCar.Accessory += "\nplus ordered side bags.";
            }
            if (chkHeated.Checked)
            {
                myCar.Accessory += "\nplus ordered heated seats.";
            }
            if (chkInterior.Checked)
            {
                myCar.Accessory += "\nplus ordered an interior package.";
            }
            if (chkDVD.Checked)
            {
                myCar.Accessory += "\nplus ordered a DVD player.";
            }

            // Display Payment Method in txtOrder.
            if (radCash.Checked) // If cash is selected
            {
                myCar.Payment += "\nPayment method: Cash.";
            }
            else if (radLease.Checked) // If lease is selected
            {
                myCar.Payment += "\nPayment method: Lease.";
            }
            else if (radFinancing.Checked) // If finance is selected
            {
                myCar.Payment += "\nPayment method: Finance.";
            }
            else
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            txtOrder.Text = myCar.Color + myCar.EngineType + myCar.Accessory + myCar.Payment; // Display the color of the car using the getter method
        }
    }
}
