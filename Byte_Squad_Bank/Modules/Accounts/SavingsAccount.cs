using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Accounts
{
    public class SavingsAccount : Account
    {
        public decimal Interest {  get; set; }

        public SavingsAccount(string name, Currency currency, decimal balance, decimal interest) : base(name, currency, balance) 
        { 
            Interest = interest;
        }
    }
}
