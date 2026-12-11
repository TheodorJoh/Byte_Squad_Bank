using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Accounts
{
    public class CheckingsAccount : Account
    {
        public CheckingsAccount(string name, Currency currency, decimal balance) : base(name, currency, balance) { }
    }
}
