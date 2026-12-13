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

        //This method is used in the HandelWithdrew method and its purpose is to take money from one account.
        public decimal Withdraw()
        {
            
           decimal amount = Helper_Methods.TheRightAmountD(Balance);

            Balance = Balance - amount;

            Console.WriteLine("Ditt nya salo: " + Balance);   

            return amount;
            
        }
        //WithdrewTransfer and DepositTransfer is based on the other deposit and withdrawal method but change,
        //so it can transfer to the users different accounts. 
        public decimal WithdrawTransfer()
        {

            decimal amount = Helper_Methods.TheRightAmountD(Balance);

            if(amount == 0)
            {
                return 0;
            }

            Balance = Balance - amount;

            Console.WriteLine("Ditt nya salo: " + Balance);

            return amount;
        }
        //Deposit is a method that only adds money to an account. 

        //Most of these take help of different versions of the right amount methods.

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
