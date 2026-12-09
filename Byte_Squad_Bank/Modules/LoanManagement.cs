//using System;
//using System.Collections.Generic;
//using System.Security.Cryptography.X509Certificates;
//using System.Text;

//namespace Byte_Squad_Bank.Modules
//{
//    public class LoanManagement
//    {
//        private CurrencyManagment CurrencyManagment;
//        public LoanManagement(CurrencyManagment currencyManagment)
//        {
//            CurrencyManagment = currencyManagment;
//        }

//        public void TakeLoan(PrivateCustomer customer, Account ToAccount, decimal amount)
//        {
//            if (amount <= 0)
//            {
//                Console.WriteLine("Invalid loan ammount.");
//                return;
//            }

//            if (!customer.Accounts.Contains(ToAccount))
//            {
//                Console.WriteLine("Account does not belong to customer. ");
//                return;
//            }

//            //sparar kundens totala saldo från alla kontom
//            decimal totalBalance = 0;

//            //här skapar jag en foreach för att gå igenom kundens alla konton och lägger ihop saldon.
//            //vi skapar och sparar saldo, går igenom en konto, vilken samling, och lägger till ett total saldo.
//            foreach (Account account in customer.Accounts)
//            {
//                totalBalance += account.Balance;
//            }

//            decimal maxLoan = totalBalance * 5;


//            if (amount > maxLoan)
//            {
//                Console.WriteLine("Loan is too high");
//                return;

//            }

//            //bestämmer räntan på lånet till 5%
//            decimal interestRate = 0.05m;

//            //räknar ut hur mycket kunden måste betala tilbaka i ränta
//            decimal interest = amount * interestRate;

//            // lägger ihop lånebeloppet plus rentan för att få otala summan på återbetalning
//            decimal totalRepayment = amount + interest;

//            //lånebelopp, ränta och fullt återbetalning.
//            Console.WriteLine($"loan amount: {amount}");
//            Console.WriteLine($"loan plus rent payment: {interest}");
//            Console.WriteLine($"total for repayment: {totalRepayment}");

//            //lägger till lånebeloppet inn på konto.
//            ToAccount.Balance += amount;
//            //uppdaterar kundens totala skuld med lånebelopp plus ränta. 
//            customer.TotalDebt += totalRepayment;

//            decimal maxLoan = (totalBalance * 5) - customer.TotalDebt;
          

            
//        }

//    }
//}
