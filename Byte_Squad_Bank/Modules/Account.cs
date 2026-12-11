using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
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

        public void Withdraw()
        {
            
           decimal amount = Helper_Methods.TheRightAmountD(Balance);

            Balance = Balance - amount;

            Console.WriteLine("Ditt nya salo: " + Balance);   
            
        }

        public void Deposit()
        {

            decimal amount = Helper_Methods.TheRightAmountW(Balance);

            Balance = Balance + amount;

            Console.WriteLine("Ditt nya salo: " + Balance);

        }

        public int IntDoNotCrash()
        {

            string Input = Console.ReadLine();

            bool Nummber;
            int NewInt;
            Nummber = int.TryParse(Input, out NewInt);

            return NewInt;

        }

        public decimal DecimalDoNotCrash()
        {

            string Input = Console.ReadLine();

            bool Nummber;
            decimal NewDecimal;
            Nummber = decimal.TryParse(Input, out NewDecimal);

            return NewDecimal;

        }

    }
}
