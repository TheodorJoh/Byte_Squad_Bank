using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Bank
    {
        public List<User> Users { get; set; }
        public string BankName { get; set; }
        public Bank(string Bankname)
        {
            BankName = Bankname;
        }


        public bool CheckLogin(string username, string password, out User user)
        {
            foreach (User LoopUser in Users.username)
            {
                if (LoopUser.username == username && LoopUser.password == password)
                {
                    user = LoopUser;
                    return true;
                }
            }
            user = null;
            return false;
        }
    }
}
