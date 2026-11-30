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
            Users = new List<User>();
            Admins = new List<Admin>();
        }

        public void AddUser(string Username, string Pincode)
        {
            User NewUser = new User(Username, Pincode);
            Users.Add(NewUser);
        }

        public void AddAdmin(string Username, string Pincode)
        {
            Admin NewAdmin = new Admin(Username, Pincode);
            Admins.Add(NewAdmin);
        }

        public bool CheckUserLogin(string username, string password, out User user)
        {
            foreach (User LoopUser in Users)
            {
                if (LoopUser.Username == username && LoopUser.Pincode == password)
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
            foreach (Admin LoopAdmin in Admins)
            {
                if (LoopAdmin.Username == username && LoopAdmin.Pincode == password)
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
