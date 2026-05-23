using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserAccountNameSpace
{


    internal class Cashier : UserAccount
    {
        private string department;
        public Cashier (string name, string dept,string uName, string password)
            : base (name, uName, password)
        {
            department = dept;
        }
        public override bool ValidateLogin(string uName, string password)
        {
            return base.ValidateLogin(uName, password);
        }
        public string GetDepartment()
        {
            return department;
        }
    }
}
