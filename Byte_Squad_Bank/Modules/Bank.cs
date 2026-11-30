using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Bank
    {
        public List<User> Users { get; set; }

        public List<Admin> Admins {  get; set; }
        public string BankName { get; set; }
        public Bank(string Bankname)
        {
            BankName = Bankname;
        }


        public bool CheckUserLogin(string username, string password, out User user)
        public bool CheckLogin(string username, int password, out User user)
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

        public bool CheckAdminLogin(string username, string password, out Admin admin)
        {
            foreach (User LoopAdmin in Admins.username)
            {
                if (LoopAdmin.username == username && Admins.password == password)
                {
                    admin = LoopAdmin;
                    return true;
                }
            }
            admin = null;
            return false;
        }
    }
}
