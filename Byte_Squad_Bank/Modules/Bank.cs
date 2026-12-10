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

        public TransactionManagement TransactionManagement { get; set; }


        public string BankName { get; set; }
        public Bank(string Bankname)
        {
            BankName = Bankname;
            CurrencyManagment = new CurrencyManagment();
            TransactionManagement = new TransactionManagement(CurrencyManagment);
            AccountManagement = new AccountManagement(CurrencyManagment);
            UserManagement = new UserManagement(AccountManagement, TransactionManagement);

            UserManagement.CreateUser("Anas", "1234", "Admin");
            UserManagement.CreateUser("Theodor", "1234", "Customer");
            UserManagement.CreateUser("Felix", "1234", "Customer");
        }
    }
}
