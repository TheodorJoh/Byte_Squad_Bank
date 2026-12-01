using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class CheckingsAccount : Account
    {
        public CheckingsAccount(string name, Currency currency, decimal balance) : base(name, currency, balance) { }
    }
}
