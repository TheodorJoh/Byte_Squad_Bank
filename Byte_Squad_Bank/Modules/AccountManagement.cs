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

        public AccountManagement(UserManagement userManagement, CurrencyManagment currencyManagement)
        {
            UserManagement = userManagement;
            CurrencyManagement = currencyManagement;

        }

        public List<Account> AccountList = new List<Account>();
        private Dictionary<int, List<Account>> UserAccounts = new Dictionary<int, List<Account>>();
        
        
        public void AddCheckingAccount(PrivateCustomer customer, string name, Currency currency)
        {
            CheckingsAccount NewAccount = new CheckingsAccount(name, currency, 0);
            UserAccounts[customer.UserID].Add(NewAccount);
        }


        public void creatNewAccount(Account konto)
        {
            AccountList.Add(konto);
        }

        public void ShowAccount()
        {
            Console.WriteLine("------ konton ------");
            foreach (Account Item in AccountList)
            {
                Console.WriteLine($"{Item.Name} : {Item.Currency} : {Item.Balance}");
            }
        }

        public void AddCheckingAccount(PrivateCustomer customer, string name, Currency currency)
        {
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
