using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class LoanManagement
    {
        private CurrencyManagment CurrencyManagment;
        public LoanManagement(CurrencyManagment currencyManagment)
        {
            CurrencyManagment = currencyManagment;
        }

        public void TakeLoan(PrivateCustomer customer, Account ToAccount, decimal amount)
        {

        }
    }
}
