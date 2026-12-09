using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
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
            CheckingsAccount NewAccount = new CheckingsAccount(name, currency, 100); //Change balance back to 0 after testing is done // Theodor
            userAccounts[customer.UserID].Add(NewAccount);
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

        public List<Account> GetAccountsList(PrivateCustomer customer)
        {
            return userAccounts[customer.UserID];
        }

        public void ShowAccounts(PrivateCustomer customer)
        {
            List<Account> CustomerAccounts = GetAccountsList(customer);
            if (CustomerAccounts.Count() == 0)
            {
                Console.WriteLine("Du har inga konton");
            }
            int counter = 1; 
            Console.WriteLine("--- Dina konton ---");
            foreach(Account account in CustomerAccounts)
            {
                Console.WriteLine($"{counter}. {account.Name} - {account.Balance:N2} {account.Currency.Code}");
                counter++;
            }
        }

        public Account ChooseAnAccount(PrivateCustomer customerSender, string AskedFor)
        {
            List<Account> SenderAccounts = GetAccountsList(customerSender);
            if(SenderAccounts.Count() == 0)
            {
                Console.WriteLine("Du har inga konton");
                return null;
            }
            Console.WriteLine($"{AskedFor}");
            Console.WriteLine();
            ShowAccounts(customerSender);
            int AccountChoice = Helper_Methods.ReadInt($"Välj 1-{SenderAccounts.Count()}: ",1, SenderAccounts.Count());
            return SenderAccounts[AccountChoice-1]; // -1 because the index of the list starts at 0 and the counter starts at 1.
        }

        public void AddUserToAccountsList(int userID)
        {
            if(!userAccounts.ContainsKey(userID)) 
            {
                userAccounts[userID] = new List<Account>();
            }
        }
    }
}
