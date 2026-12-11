using Byte_Squad_Bank.Modules.Accounts;
using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class LoanManagement
    {
        private CurrencyManagment CurrencyManagment;
        private AccountManagement AccountManagement;
        public LoanManagement(CurrencyManagment currencyManagment, AccountManagement accountManagement)
        {
            CurrencyManagment = currencyManagment;
            AccountManagement = accountManagement;
        }

        public void TakeLoan(PrivateCustomer customer, Account ToAccount, decimal amount)
        {

             
            if (amount <= 0)
            {
                Console.WriteLine("Invalid loan ammount.");
                return;
            }

            List<Account> accounts = AccountManagement.GetAccountsList(customer);

            if (!accounts.Contains(ToAccount))
            {
                Console.WriteLine("Account does not belong to customer. ");
                return;
            }

        //    //sparar kundens totala saldo från alla kontom
        //    decimal totalBalance = 0;

            //här skapar jag en foreach för att gå igenom kundens alla konton och lägger ihop saldon.
            //vi skapar och sparar saldo, går igenom en konto, vilken samling, och lägger till ett total saldo.
            foreach (Account account in accounts)
            {
                //växlar varje kontos sldo till SEK innan vi lägger ihop saldon.
                totalBalance += CurrencyManagment.Convert(account.Balance, account.Currency, Currency.SEK);
            }

            decimal totalDebt = 0;

            //sparar tidigare lånbelopp utan ränta
            decimal totalBorrowed = 0;

            //en loop som går igenom alla lån som kunden har tagit.
            //loopen beräknar skuld direkt från list utan att behöva spara separat i totaldebt.
            foreach (Loan loan in customer.Loans)
            {

                totalDebt += loan.Amount + loan.Interest;
                totalBorrowed += loan.Amount;

            }

            decimal ownBalance = totalBalance - totalBorrowed;

            decimal maxLoan = (totalBalance * 5) - totalDebt;


        //    if (amount > maxLoan)
        //    {
        //        Console.WriteLine("Loan is too high");
        //        return;

        //    }

        //    //bestämmer räntan på lånet till 5%
        //    decimal interestRate = 0.05m;

        //    //räknar ut hur mycket kunden måste betala tilbaka i ränta
        //    decimal interest = amount * interestRate;

        //    // lägger ihop lånebeloppet plus rentan för att få otala summan på återbetalning
        //    decimal totalRepayment = amount + interest;

            if (totalRepayment > maxLoan)
            {
                Console.WriteLine("Loan is too high");
                return;
            }

            //lånebelopp, ränta och fullt återbetalning.
            Console.WriteLine($"loan amount: {amount}");
            Console.WriteLine($"loan plus rent payment: {interest}");
            Console.WriteLine($"total for repayment: {totalRepayment}");

            //nytt låneobjekt med lånbelopp och räntakostnad
            Loan newLoan = new Loan(amount, interest);

            customer.Loans.Add(newLoan);

            //växlar lånebeloppet från SEK till valutan på kundens valda konto
            decimal convertedAmount = CurrencyManagment.Convert(amount, Currency.SEK, ToAccount.Currency);

            //lägger till lånebeloppet inn på konto.  
            ToAccount.Balance += convertedAmount;
          

            
        //}

    }
}
