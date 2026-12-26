using System;
using System.Collections.Generic;
using System.Text;

namespace CarDealership
{
    internal class clsCar
    {
        // Class-level variables
        public string Color = ""; // Holds the color of the car
        public string EngineType = ""; // Holds the engine type of the car
        public string Accessory = ""; // Holds the accessory of the car
        public string Payment = ""; // Holds the payment method of the car
        //setter for color
        public void SetColor(string value)
        {
            Color = value;
        }

        //getter for color
        public string GetColor()
        {
            return Color;
        }

        //setter for engine type
        public void SetEngineType(string value)
        {
            EngineType = value;
        }

        //getter for engine type
        public string GetEngineType()
        {
            return EngineType;
        }

        //setter for accessory
        public void SetAccessory(string value)
        {
            Accessory = value;
        }

        //getter for accessory
        public string GetAccessory()
        {
            return Accessory;
        }

        //setter for payment
        public void SetPayment(string value)
        {
            Payment = value;
        }

        //getter for payment
        public string GetPayment()
        {
            return Payment;
        }
    }
}
