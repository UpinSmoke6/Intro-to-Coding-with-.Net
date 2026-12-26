using System;
using System.Collections.Generic;
using System.Text;

namespace DereksPizzaRia
{
    internal class clsPizza
    {
        //creating variables for the class (properties)
        public string Size = "";
        public string Toppings = "";
        public string Delivery = "";
        public string Sides = "";
        //creating setter for size.
        public void setSize(string value)
        {
            Size = value;
        }

        //create getter for size.
        public string getSize()
        {
            return Size;
        }
        

        // setter for toppings.
        public void setToppings(string value)
        {
            Toppings = value;
        }

        // getter for toppings.
        public string getToppings()
        {
            return Toppings;
        }

        //setter for delivery.
        public void setDelivery(string value)
        {
            Delivery = value;
        }

        //getter for delivery.
        public string getDelivery()
        {
            return Delivery;
        }

        //Setter for sides.
        public void setSides(string value)
        {
            Sides = value;
        }
        //Getter for sides.
        public string getSides()
        {
            return Sides;
        }

    }
}
