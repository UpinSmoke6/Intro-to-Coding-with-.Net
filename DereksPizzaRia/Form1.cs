namespace DereksPizzaRia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //populate the combo box
            cboDelivery.Items.Add("Delivery");
            cboDelivery.Items.Add("Pickup");
            cboDelivery.Items.Add("DoorDash");
            cboDelivery.Items.Add("Dine In");
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            string strOrder; // variable to hold summary.

            if (chkNew.Checked)
            {
                strOrder = "Welcome " + txtName.Text;
            }
            else
            {
                strOrder = "Welcome Back " + txtName.Text;
            }

            //Get the sizes of pizzas ordered
            if (radSmall.Checked)
            {
                strOrder += ". You have ordered a small pizza with ";
            }
            else if (radMedium.Checked)
            {
                strOrder += ". You have ordered a medium pizza with ";
            }
            else if (radLarge.Checked)
            {
                strOrder += ". You have ordered a large pizza with ";
            }

            //Check for toppings
            if (chkCheese.Checked)
            {
                strOrder += "extra cheese ";
            }
            if (chkPepperoni.Checked)
            {
                strOrder += "pepperoni ";
            }
            if (chkSausage.Checked)
            {
                strOrder += "sausage ";
            }
            if (chkMushrooms.Checked)
            {
                strOrder += "mushrooms ";
            }
            if (chkOnions.Checked)
            {
                strOrder += "onions ";
            }
            if (chkAnchovies.Checked)
            {
                strOrder += "anchovies";
            }

            //Check for side order Listbox
            strOrder += ". You have chosen the following side order: " + lstSides.SelectedItem + "as a side dish.";

            //Check for delivery combobox
            if (cboDelivery.SelectedIndex == 0)
            {
                strOrder += " Your pizza will arrive in 30 minutes!";
            }
            else if (cboDelivery.SelectedIndex == 1)
            {
                strOrder += " We will have your pizza ready for you in 20 minutes for pickup!";
            }
            else if (cboDelivery.SelectedIndex == 2)
            {
                strOrder += " Your pizza will arrive in 30 minutes for DoorDash.";
            }
            else if (cboDelivery.SelectedIndex == 3)
            {
                strOrder += " Table will be ready in 10 minutes! See you inside!";
            }

            // Display the order summary
            txtOrder.Text = strOrder;
        }

        private void btnClass_Click(object sender, EventArgs e)
        {
            // create an instance of the clsPizza class
            clsPizza Pizza = new clsPizza();
            // Determine the Size of Pizza
            if (radSmall.Checked)
            {
                Pizza.Size = "Small";
            }
            else if (radMedium.Checked)
            {
                Pizza.Size = "Medium";
            }
            else if (radLarge.Checked)
            {
                Pizza.Size = "Large";
            }


            //Check for toppings
            if (chkCheese.Checked)
            {
                Pizza.Toppings = Pizza.Toppings + "extra cheese ";
            }
            if (chkPepperoni.Checked)
            {
                Pizza.Toppings = Pizza.Toppings + "pepperoni ";
            }
            if (chkSausage.Checked)
            {
                Pizza.Toppings = Pizza.Toppings + "sausage ";
            }
            if (chkMushrooms.Checked)
            {
                Pizza.Toppings = Pizza.Toppings + "mushrooms ";
            }
            if (chkOnions.Checked)
            {
                Pizza.Toppings = Pizza.Toppings + "onions ";
            }
            if (chkAnchovies.Checked)
            {
                Pizza.Toppings = Pizza.Toppings + "anchovies ";
            }

            //Check for side order Listbox
            if (lstSides.SelectedIndex != -1)
            {
                Pizza.Sides = lstSides.SelectedItem.ToString();
            }
            else
            {
                Pizza.Sides = "No side order selected.";
            }

            // check delivery method
            if (cboDelivery.SelectedIndex == 0)
            {
                Pizza.Delivery = " Your pizza will arrive in 30 minutes!";
            }
            else if (cboDelivery.SelectedIndex == 1)
            {
                Pizza.Delivery = " We will have your pizza ready for you in 20 minutes for pickup!";
            }
            else if (cboDelivery.SelectedIndex == 2)
            {
                Pizza.Delivery = " Your pizza will arrive in 30 minutes for DoorDash.";
            }
            else if (cboDelivery.SelectedIndex == 3)
            {
                Pizza.Delivery = " Table will be ready in 10 minutes! See you inside!";
            }

            // check size of pizza.
            txtOrder.Text = "You have ordered a " + Pizza.Size + " pizza with " + Pizza.Toppings + " as toppings. Sides include: " + Pizza.Sides + ". " + Pizza.Delivery;
        }
    }
}