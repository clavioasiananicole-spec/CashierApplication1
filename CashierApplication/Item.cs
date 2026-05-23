using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ItemNameSpace
{
    internal class Item
    {
        protected string item_name;
        protected double item_price;
        protected int item_quantity;
        private double total_price;

        public Item (string name, double price, int quantity)
        {
            item_name = name;
            item_price = price;
            item_quantity = quantity;
        }
        public virtual double GetTotalPrice()
        {
            total_price = item_price * item_quantity;
            return total_price;
        }
        public virtual void SetPayment(double amount)
        {
        }
        protected void SetTotalPrice(double value)
        {
            total_price = value;
        }
        protected double GetStoredTotalPrice()
        {
            return total_price;
        }
    }
}
