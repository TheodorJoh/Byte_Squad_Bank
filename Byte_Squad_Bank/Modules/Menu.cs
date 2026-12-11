using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Xml.Linq;

namespace Byte_Squad_Bank.Modules
{
    public class Menu
    {

        public static void ShowCustomerMenu(PrivateCustomer customer, Bank bank)
        {
            int menuChoice;
            Console.Clear();
            Console.WriteLine($"Välkommen {customer.Username}");
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Visa konton och saldon");
                Console.WriteLine("2. Gör en överföring mellan konton");
                Console.WriteLine("3. Gör en överföring till annan kund");
                Console.WriteLine("4. Sätt in pengar");
                Console.WriteLine("5. Ta ut pengar");
                Console.WriteLine("6. Skapa nytt konto");
                Console.WriteLine("7. Ta ett lån");
                Console.WriteLine("8. Visa transaktioner");
                Console.WriteLine("9. Logga ut");
                while (true)
                {
                    Console.Write("Välj (1-9): ");
                    try
                    {
                        menuChoice = Int32.Parse(Console.ReadLine());
                        if (menuChoice < 1 || menuChoice > 9)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        break;
                    }
                    catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                    catch (ArgumentOutOfRangeException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer mellan 1-9"); }
                    catch (OverflowException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer mellan 1-9"); }
                }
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

                        //TransferToAccount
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

                        //CreateAccunt()

                        break;
                    case 7:
                        //TakeLoan()
                        break;
                    case 8:
                        //ShowTransactions()
                        break;
                    case 9:
                        // Case 9 logs the user out, resetting them back into the login loop.
                        //Logout()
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

        public static void ShowAdminMenu(Admin admin, Bank bank)
        {
            int menuChoice;
            Console.Clear();
            Console.WriteLine($"Välkommen {admin.Username}");
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Skapa ny användare");
                Console.WriteLine("2. Uppdatera växelkursen");
                Console.WriteLine("3. Visa alla användare");
                Console.WriteLine("4. Logga ut");
                while (true)
                {
                    Console.Write("Välj (1-4): ");
                    try
                    {
                        menuChoice = Int32.Parse(Console.ReadLine());
                        if (menuChoice < 1 || menuChoice > 4)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        break;
                    }
                    catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                    catch (ArgumentOutOfRangeException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer mellan 1-4"); }
                    catch (OverflowException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer mellan 1-4"); }
                }
                Console.WriteLine("");
                //Calls the method that matches the users choice.
                Console.Clear();
                switch (menuChoice)
                {
                    case 1:
                        HandleCreateUser(bank);
                        break;
                    case 2:
                        //UpdateRates()
                        break;
                    case 3:
                        HandleShowUsers(bank);
                        break;
                    case 4:
                        //Logout()
                        return;
                    default:
                        break;
                }
                Helper_Methods.WaitForEnter();
            }
        }

        // --------------------------------------- Customer Handlers ---------------------------------------------------

        public static void HandleShowAccounts(PrivateCustomer customer, Bank bank)
        {
            bank.AccountManagement.ShowAccounts(customer);
        }

        public static void HandleTransferTo(PrivateCustomer SenderCustomer, Bank bank)
        {
            Account FromAccount;
            User ReceivingCustomer;
            Console.WriteLine("--- Överföring till annan kund ---");
            while (true) {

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
                Console.WriteLine($"{i+1}. {ReceiverAccounts[i].Name}");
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

            //Convert the amount into the receivers currency and then withdraw and deposit
            decimal convertedAmount = bank.CurrencyManagment.Convert(amount, FromAccount.Currency, ToAccount.Currency);
            FromAccount.Balance = FromAccount.Balance - convertedAmount; // Replace with Withdraw method when done.
            ToAccount.Balance = ToAccount.Balance + convertedAmount; // Replace with deposit method when done
            Console.WriteLine($"Överföring slutförd. Nytt slado på ditt {FromAccount.Name} - {FromAccount.Balance:N2}");

        }


            //Theodor

        public static void HandleDeposit(PrivateCustomer customer, Bank bank) 
        {
            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ge pengar till?");

            ChosenAccount.Deposit();

            //Felix
        }

        public static void HandleTransferOwn(PrivateCustomer customer, Bank bank)
        {

            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ta ut pengar ifrån?");
            
            decimal Transfer = ChosenAccount.WithdrawTransfer();
            
            Account ChosenAccount2 = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ge pengarna till?");

            decimal ConTransfer = bank.CurrencyManagment.Convert(Transfer, ChosenAccount.Currency, ChosenAccount2.Currency);

            ChosenAccount2.DepositTransfer(ConTransfer);
            //Felix

        }

        public static void HandleWithdraw(PrivateCustomer customer, Bank bank)
        {
            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ta ut pengar ifrån?");

            ChosenAccount.Withdraw();

        }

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
            
                case (1,1): bank.AccountManagement.AddCheckingAccount(customer, name, Currency.SEK); break;
                case (1,2): bank.AccountManagement.AddCheckingAccount(customer, name, Currency.EUR); break;
                case (1,3): bank.AccountManagement.AddCheckingAccount(customer, name, Currency.USD); break;
                case (2,1): bank.AccountManagement.AddSavingsAccount(customer,"+ " + name, Currency.SEK, interest); break;
                case (2,2): bank.AccountManagement.AddSavingsAccount(customer,"+ " + name, Currency.EUR, interest); break;
                case (2,3): bank.AccountManagement.AddSavingsAccount(customer,"+ " + name, Currency.USD, interest); break;

            }
        }

        public static void HandleTakeLoan(PrivateCustomer customer, Bank bank) { 
            //Albion
        }

        public static void HandleShowTransactions(PrivateCustomer customer) { 
            //Theodor
        }

        // --------------------------------------  Admin Handlers ------------------------------------------------------
        private static void HandleShowUsers(Bank bank)
        {
            bank.UserManagement.ShowUsers();
        }
        private static void HandleCreateUser(Bank bank)
        {
            Console.Write("Användarnamn: ");
            string username = Console.ReadLine() ?? "";

            Console.Write("Pincode: ");
            string pincode = Console.ReadLine() ?? "";

            Console.WriteLine("1. Customer");
            Console.WriteLine("2. Admin");
            Console.WriteLine("3. SystemOwner");
            Console.Write("Välj roll: ");

            string? choice =  Console.ReadLine();
            string role = "";

            if (choice == "1")
                role = "Customer";
            else if (choice == "2")
                role = "Admin";
            else if (choice == "3")
                role = "SystemOwner";

            User? user = bank.UserManagement.CreateUser(username, pincode, role);

            if (user != null)
                Console.WriteLine("Användaren skapades!");
            else
                Console.WriteLine("Kunde inte skapa användaren.");
        }

        private static void HandleChangeUsername(Bank bank) { 
            //Albion
        }

        private static void HandleUpdateRates(Admin admin, Bank bank) { 
            //Theodor
        }

    }
}
