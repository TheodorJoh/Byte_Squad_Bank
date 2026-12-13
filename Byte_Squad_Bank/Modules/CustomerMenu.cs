using Byte_Squad_Bank.Modules.Accounts;
using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Security.Principal;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    //CustomerMenu class
    //This class hold the menus for customers. 
    //The class also holds all the handllers for methods concerning customers.
    //Methods:
    //ShowCustomerMenu()
    //HandleShowAccounts()
    //HandleTransferOwn()
    //HandleTransferTo()
    //HandleDeposit()
    //HandleWithdraw()
    //HandleAddAccount()
    //HandleTakeLoan()
    //HandleShowTransactions()

    public class CustomerMenu
    {
        //The ShowCustomerMenu() method is used to print the customer menu
        //Parameters:
        // customer stands for the customer who you are showing the menu for and will be used by other methods later.
        // bank stands for the bank object which basically holds all the objects through its dependencies.
        // Returns:
        // void
        public static void ShowCustomerMenu(PrivateCustomer customer, Bank bank)
        {
            int menuChoice;
            Console.Clear();
            Console.WriteLine($"Välkommen {customer.Username}");
            while (true)
            {
                Console.Clear();
                bank.TransactionManagement.CheckTransactionsTimer();
                Console.WriteLine("1. Visa konton och saldon");
                Console.WriteLine("2. Gör en överföring mellan konton");
                Console.WriteLine("3. Gör en överföring till annan kund");
                Console.WriteLine("4. Sätt in pengar");
                Console.WriteLine("5. Ta ut pengar");
                Console.WriteLine("6. Skapa nytt konto");
                Console.WriteLine("7. Ta ett lån");
                Console.WriteLine("8. Visa transaktioner");
                Console.WriteLine("9. Logga ut");
                menuChoice = Helper_Methods.ReadInt("Välj (1-9): ", 1, 9);
                Console.WriteLine("");
                //Calls the method that matches the users choice.
                Console.Clear();
                switch (menuChoice)
                {
                    case 1:
                        HandleShowAccounts(customer, bank);
                        break;
                    case 2:
                        HandleTransferOwn(customer, bank);
                        break;
                    case 3:
                        HandleTransferTo(customer, bank);
                        break;
                    case 4:
                        HandleDeposit(customer, bank);
                        break;
                    case 5:
                        HandleWithdraw(customer, bank);
                        break;
                    case 6:
                        HandleAddAccount(customer, bank);
                        break;
                    case 7:
                        HandleTakeLoan(customer, bank);
                        break;
                    case 8:
                        HandleShowTransactions(customer, bank);
                        break;
                    case 9:
                        // Case 9 logs the user out, resetting them back into the login loop.
                        return;
                    default:
                        break;
                }
                Helper_Methods.WaitForEnter();
                if (customer.LockedOut)
                {
                    return;
                }
            }
        }

        // --------------------------------------- Customer Handlers ---------------------------------------------------

        //The HandleShowAccounts method is used to print a list of all the accounts of a specific user.
        //Parameters:
        // customer stands for the customer whose accounts are to be shown to.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        public static void HandleShowAccounts(PrivateCustomer customer, Bank bank)
        {
            bank.AccountManagement.ShowAccounts(customer);
        }

        //The HandleTransferOwn() method is used to make a transfer between ones own accounts
        //Parameters:
        // customer stands for the customer who wants to make a transfer between their accounts.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void

        private static void HandleTransferOwn(PrivateCustomer customer, Bank bank)
        {

            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ta ut pengar ifrån?");

            decimal Transfer = ChosenAccount.WithdrawTransfer();
            if(Transfer == 0)
            {
                return;
            }
            Account ChosenAccount2 = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ge pengarna till?");
            
            decimal ConTransfer = bank.CurrencyManagment.Convert(Transfer, ChosenAccount.Currency, ChosenAccount2.Currency);

            ChosenAccount2.DepositTransfer(ConTransfer);
            bank.TransactionManagement.CreateTransfer(customer, customer, ChosenAccount, ChosenAccount2, ConTransfer);
            //Felix

        }

        //The HandleTransferTo() method is used to make a transfer between two customers
        //Parameters:
        // SenerCustomer stands for the customer who originally wanted to send a transfer to another customer.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        private static void HandleTransferTo(PrivateCustomer SenderCustomer, Bank bank)
        {
            Account FromAccount;
            User ReceivingCustomer;
            Console.WriteLine("--- Överföring till annan kund ---");
            while (true)
            {

                // --- Choose the user that you want to transfer money to. ---

                Console.WriteLine("Skriv in användarnamnet på kunden du vill skicka pengar till!");
                Console.Write("Användarnamn: ");
                string Username = Console.ReadLine();
                ReceivingCustomer = bank.UserManagement.FindUser(Username);
                if (ReceivingCustomer == null)
                {
                    Console.WriteLine("Användare hittades inte");
                }
                else if (ReceivingCustomer.GetType() == typeof(Admin))
                {
                    Console.WriteLine("Kan bara skicka pengar till kunder");
                }
                else if (ReceivingCustomer == SenderCustomer)
                {
                    Console.WriteLine("Du kan inte skicka till dig själv");
                }
                else
                {
                    break;
                }
            }

            // --- Choose what account you want to send money from. ---

            Console.WriteLine();
            FromAccount = bank.AccountManagement.ChooseAnAccount(SenderCustomer, "Vilket konto vill du skicka pengar från?");
            Console.WriteLine();
            if (FromAccount == null)
            {
                return;
            }
            List<Account> ReceiverAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)ReceivingCustomer);

            // --- Choose what account you want to transfer money to. ---

            Console.WriteLine($"Vilket av {ReceivingCustomer.Username}s konton skall ta emot pengarna");
            for (int i = 0; i < ReceiverAccounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {ReceiverAccounts[i].Name}");
            }
            int ReceiverAccountChoice = Helper_Methods.ReadInt($"Välj (1-{ReceiverAccounts.Count()}): ", 1, ReceiverAccounts.Count());
            Account ToAccount = ReceiverAccounts[ReceiverAccountChoice - 1];

            // --- How much do they want to send ---

            Console.WriteLine();
            Console.WriteLine("Hur mycket vill du skicka?");
            decimal amount = Helper_Methods.ReadDecimal("Summa: ");
            if (amount == 0)
            {
                Console.WriteLine("Du kan inte skicka 0");
                return;
            }
            else if (amount < 0)
            {
                Console.WriteLine("Du kan inte skicka negativa värden");
                return;
            }
            else if (amount > FromAccount.Balance)
            {
                Console.WriteLine("Du har inte tillräckligt med pengar på konton för att göra den här överföringen!");
                return;
            }

            // Pincode check

            Console.WriteLine();
            if (!Helper_Methods.CheckPincode(SenderCustomer))
            {
                return;
            }
            Console.WriteLine();


            bank.TransactionManagement.CreateTransfer(SenderCustomer, (PrivateCustomer)ReceivingCustomer, FromAccount, ToAccount, amount);

        }



        //The HandleDeposit() method is used to deposit a certain amount of money into one of a users accounts.
        //Parameters:
        // customer stands for the customer who wants to make a deposit.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        public static void HandleDeposit(PrivateCustomer customer, Bank bank)
        {
            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ge pengar till?");

            bank.TransactionManagement.CreateTransfer(null, customer, null, ChosenAccount, ChosenAccount.Deposit());

            //Felix
        }

        //The HandleWithdraw() method is used to withdraw a certain amount of money from one of a users accounts.
        //Parameters:
        // customer stands for the customer who wants to make a withdraw.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        public static void HandleWithdraw(PrivateCustomer customer, Bank bank)
        {
            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ta ut pengar ifrån?");

            if (!Helper_Methods.CheckPincode(customer))
            {
                return;
            }
            bank.TransactionManagement.CreateTransfer(customer, null, ChosenAccount, null, ChosenAccount.Withdraw());
        }

        //The HandleAddAccount() method is used to choose what kind of account a user wants to create and then add the account to the users list of accounts.
        //Parameters:
        // customer stands for the customer who wants to create an account.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        public static void HandleAddAccount(PrivateCustomer customer, Bank bank)
        {

            Console.WriteLine("Vad vill du att konto ska hetta? ");
            string name = Console.ReadLine();


            Console.WriteLine("Vilket konto vill du skapa: ");
            Console.WriteLine("1. Privatkonto");
            Console.WriteLine("2. Sparkonto");

            int choice = Helper_Methods.ReadInt("Vilket konto vill du skapa? ", 1, 2);

            Console.WriteLine(Currency.SEK.Code);
            Console.WriteLine($"1 {Currency.SEK.Code}");
            Console.WriteLine($"2 {Currency.USD.Code}");
            Console.WriteLine($"3 {Currency.EUR.Code}");

            int choice2 = Helper_Methods.ReadInt("Vilken valuta vill du ha? ", 1, 3);

            decimal interest = 1.05m;

            switch (choice, choice2)
            {

                case (1, 1): bank.AccountManagement.AddCheckingAccount(customer, name, Currency.SEK); break;
                case (1, 2): bank.AccountManagement.AddCheckingAccount(customer, name, Currency.EUR); break;
                case (1, 3): bank.AccountManagement.AddCheckingAccount(customer, name, Currency.USD); break;
                case (2, 1): bank.AccountManagement.AddSavingsAccount(customer, "+ " + name, Currency.SEK, interest); break;
                case (2, 2): bank.AccountManagement.AddSavingsAccount(customer, "+ " + name, Currency.EUR, interest); break;
                case (2, 3): bank.AccountManagement.AddSavingsAccount(customer, "+ " + name, Currency.USD, interest); break;

            }
        }

        //The HandleTakeLoan() method is used to take a loan for a user.
        //Parameters:
        // customer stands for the customer who wants to take a loan.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        public static void HandleTakeLoan(PrivateCustomer customer, Bank bank)
        {
            //Albion

            //hämtar kundens konton från gruppens befintliga kontohantering.
            List<Account> accounts = bank.AccountManagement.GetAccountsList(customer);

            if (accounts.Count == 0)
            {
                Console.WriteLine("Du har inga bankkonton.");
                return;
            }

            Console.WriteLine("Välj vilket konto du vill få lånet insatt på:");

            //går igenom kundens alla konton och ger varje konto ett nummer i menyn 
            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {accounts[i].Name} - {accounts[i].Balance:N2} {accounts[i].Currency.Code}");
            }

            //använder vår hjälpmetod för att kontrollera att kunden väljer giltigt konto
            int choice = Helper_Methods.ReadInt("Välj konto: ", 1, accounts.Count);

            Account selectedAccount = accounts[choice - 1];

            Console.Write("Hur mycket vill du låna i SEK? ");

            //kontrollerar att kunden skriver ett giltigt belopp och sparar det i amount
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
            {
                Console.WriteLine("Ogiltigt belopp.");
                return;
            }

            bank.LoanManagement.TakeLoan(customer, selectedAccount, amount);
        }

        //The HandleShowTransactions() method is used show a user their complete transactions and their pending transactions.
        //Parameters:
        // customer stands for the customer who wants to see their transactions.
        // bank stands for the bank object which is used because it holds all of the methods of AccountManagement through its dependency.
        // Returns:
        // void
        public static void HandleShowTransactions(PrivateCustomer customer, Bank bank)
        {
            bank.TransactionManagement.ShowTransactions(customer);
        }

    }
}
