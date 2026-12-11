using Byte_Squad_Bank.Modules.Accounts;
using Byte_Squad_Bank.Modules.Users;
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
        // gör så att banken kan komma åt lånehatnteringen.
        public LoanManagement LoanManagement { get; set; }


        public string BankName { get; set; }
        public Bank(string Bankname)
        {
            BankName = Bankname;
            CurrencyManagment = new CurrencyManagment();
            CurrencyManagment.UpdateRates();
            TransactionManagement = new TransactionManagement(CurrencyManagment);
            AccountManagement = new AccountManagement(CurrencyManagment);
            UserManagement = new UserManagement(AccountManagement, TransactionManagement);
            LoanManagement = new LoanManagement(CurrencyManagment, AccountManagement);

            //skapar lånehateringen och ger den tillgång till valutaendringen.
            LoanManagement = new LoanManagement(CurrencyManagment, AccountManagement);

            UserManagement.CreateUser("Anas", "2000", "Admin");
            UserManagement.CreateUser("Theodor", "2003", "Customer");
            UserManagement.CreateUser("Felix", "1234", "Customer");
        }
    }
}
