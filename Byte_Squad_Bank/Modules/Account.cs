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

        public void Deposit(decimal amount, AccountManagement account)
        {

            while (true)
            {
                Console.WriteLine("Till vilket konto vill du ge pengr till?");

                int val = IntDoNotCrash();

                Console.WriteLine("Hur myckte vill du sätta in?");
                decimal TaUt = DecimalDoNotCrash();

                Account c = account.AccountList[val];

                if (TaUt < 0)
                {
                    Console.WriteLine("Cant take out a negativ");

                    break;
                }

                //if (TaUt > c.Balance)
                //{
                //    Console.WriteLine("You cant take out more than you have");
                //    break;
                //}

                c.Balance = c.Balance + TaUt;

                break;
            }

            }

        public void Withdraw(decimal amount, AccountManagement account)
        {

            while (true)
            {
                Console.WriteLine("Från vilket konto vill du ta ifrån");

                int val = IntDoNotCrash();

                Console.WriteLine("Hur mycket vill du ta ut?");
                decimal TaUt = DecimalDoNotCrash();

                Account c = account.AccountList[val];

                if (TaUt < 0)
                {
                    Console.WriteLine("Cant inte ta ut ett negativt");

                    break;
                }

                if (TaUt > c.Balance)
                {
                    Console.WriteLine("Kan inte ta ut mer än vad du har");
                    break;
                }

                c.Balance = c.Balance - TaUt;

                break;

            }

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
