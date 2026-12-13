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

        public decimal Withdraw()
        {
            
           decimal amount = Helper_Methods.TheRightAmountD(Balance);

            Balance = Balance - amount;

            Console.WriteLine("Ditt nya salo: " + Balance);   

            return amount;
            
        }

        public decimal WithdrawTransfer()
        {

            decimal amount = Helper_Methods.TheRightAmountD(Balance);

            Balance = Balance - amount;

            Console.WriteLine("Ditt nya salo: " + Balance);

            return amount;
        }

        public void DepositTransfer(decimal amount)
        {


            Balance = Balance + amount;

            Console.WriteLine("Ditt nya salo: " + Balance);

        }
        public decimal Deposit()
        {

            decimal amount = Helper_Methods.TheRightAmountW(Balance);

            Balance = Balance + amount;

            Console.WriteLine("Ditt nya salo: " + Balance);

            return amount;

        }

    }
}
