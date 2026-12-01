using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Bank
    {
        public UserManagement UserManagement { get; set; }
        public CurrencyManagment CurrencyManagment { get; set; }
        public AccountManagement AccountManagement { get; set; }


        public string BankName { get; set; }
        public Bank(string Bankname)
        {
            BankName = Bankname;

            UserManagement = new UserManagement();
            CurrencyManagment = new CurrencyManagment();
            AccountManagement = new AccountManagement(UserManagement, CurrencyManagment);

            UserManagement.CreateUser("Anas", "1234", "Admin");
            UserManagement.CreateUser("Anas", "1234", "Customer");
        }
    }
}
