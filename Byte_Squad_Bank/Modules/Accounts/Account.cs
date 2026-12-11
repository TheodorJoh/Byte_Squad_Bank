using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Accounts
{
    public abstract class Account
    {
        public string Name { get; set; }
        public Currency Currency { get; set; }
        public decimal Balance { get; set; }
        

        public Account(string name, Currency currency, decimal balance)
        {
            Name = name;
            Currency = currency;
            Balance = balance;
        }

        public void Deposit(decimal amount)
        {
            Balance = Balance - amount;
        }

        public void Withdraw(decimal amount) 
        {
            Balance = Balance - amount;
        }
    }
}
