using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserAccountNameSpace
{
    internal class UserAccount
    {
        protected string full_name;
        protected string user_name;
        protected string user_password;

        protected UserAccount(string name, string uName,string password ) {
            full_name = name;
            user_name = uName;  
            user_password = password;
        }
        public virtual bool ValidateLogin (string uName, string password)
        {
            return user_name == uName && user_password == password; ;
        } 
        public string GetFullName()
        {
            return full_name;
        }
    }
}
