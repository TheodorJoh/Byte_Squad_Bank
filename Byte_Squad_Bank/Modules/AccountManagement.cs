using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class AccountManagement
    {
        public UserManagement UserManagement;
        public CurrencyManagment CurrencyManagement;

        private Dictionary<int, List<Account>> userAccounts = new Dictionary<int, List<Account>>();
        public AccountManagement(CurrencyManagment currencyManagement)
        {
            CurrencyManagement = currencyManagement;
        }

        public void AddCheckingAccount(PrivateCustomer customer, string name, Currency currency)
        {
            CheckingsAccount NewAccount = new CheckingsAccount("Lönekonto", currency, 0);
            userAccounts.Add(customer.UserID, NewAccount);
            // Create a new account
            //Add new account to the customers list of accounts
        }

        public void AddSavingsAccount(PrivateCustomer customer, string name, Currency currency, decimal interest)
        {
            // Creat a new savingsaccount
            //Add new savingaccount to the customers list of accounts
        }

        public void TransferOwn(Account fromAccount, Account toAccount, decimal amount)
        {
            //  Check that it is not the same account and that they have money

            //Convert the currency with the help of CurrencyManagement.Convert(amount, fromAccount.Currency, toAccount.Currency)
        }
    }
}
