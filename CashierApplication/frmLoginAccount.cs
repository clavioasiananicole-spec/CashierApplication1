using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UserAccountNameSpace;

namespace CashierApplication
{
    public partial class frmLoginAccount : Form
    {
        Cashier cashier = new Cashier (
            "Asiana Nicole Clavio",
            "IT Department",
            "Cashier",
            "123456"
            );
        public frmLoginAccount()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (cashier.ValidateLogin(username, password))
            {
                MessageBox.Show(
                    "Welcome " + cashier.GetFullName() +
                    "\nDepartment: " + cashier.GetDepartment());
            frmPurchaseDiscountedItem frm =new frmPurchaseDiscountedItem();

                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }

            {
                
            }
        }
    }
}
