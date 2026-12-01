using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Loan
    {
        public decimal Amount { get; set; }
        public decimal Interest { get; set; }

        public Loan(decimal amount, decimal interest)
        {
            Amount = amount;
            Interest = interest;
        }
    }
}
