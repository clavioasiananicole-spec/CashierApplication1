using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace ItemNameSpace
{
    internal class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;
        private double change;

    
        public DiscountedItem (string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            item_discount = discount * 0.01;
            discounted_price = item_price - (item_price * item_discount);

            payment_amount = discounted_price * item_quantity;
        }
        public override double GetTotalPrice()
        {
            return discounted_price * item_quantity;
        }
        public override void SetPayment(double amount)
        {
          
            change = amount - payment_amount;
        }
        public double GetChange()
        {
          
            return change;
        }
        
    }
}
