using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Reflection;
using System.Security.Principal;
using System.Text;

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
                        //TransferToAccount
                        break;
                    case 3:
                        HandleTransferTo(customer, bank);
                        break;
                    case 4:
                        //DepositMoney()
                        break;
                    case 5:
                        HandleWithdraw(customer, bank);
                        break;
                    case 6:
                        //CreateAccunt()
                        break;
                    case 7:
                        HandleTakeLoan(customer, bank);
                        break;
                    case 8:
                        HandleShowTransactions(customer, bank);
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
                bank.TransactionManagement.CheckTransactionsTimer();
                Console.WriteLine("1. Skapa ny användare");
                Console.WriteLine("2. Uppdatera växelkursen");
                Console.WriteLine("3. Visa alla användare");
                Console.WriteLine("4. Visa en användares transaktioner");
                Console.WriteLine("5. Ändra användarnamn");
                Console.WriteLine("6. Logga ut");
                while (true)
                {
                    menuChoice = Helper_Methods.ReadInt("Välj (1-6): ", 1, 6);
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
                            HandleShowUserTranscations(bank);
                            break;
                        case 5:
                            HandleChangeUsername(bank);
                            break;
                        case 6:
                            //Logout()
                            return;
                        default:
                            break;
                    }
                    Helper_Methods.WaitForEnter();
                }
            }
        }

        // --------------------------------------- Customer Handlers ---------------------------------------------------

        public static void HandleShowAccounts(PrivateCustomer customer, Bank bank)
        {
            bank.AccountManagement.ShowAccounts(customer);
        }

        public static void HandleTransferOwn(PrivateCustomer customer, Bank bank) {
            //Felix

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


            bank.TransactionManagement.CreateTransfer(SenderCustomer, (PrivateCustomer)ReceivingCustomer, FromAccount, ToAccount, amount);

        }


            //Theodor

        public static void HandleDeposit(PrivateCustomer customer) { 
          //Felix
        }

        public static void HandleWithdraw(PrivateCustomer customer, Bank bank) {
            List<Account> userAccounts = bank.AccountManagement.GetAccountsList((PrivateCustomer)customer);
            Account ChosenAccount = bank.AccountManagement.ChooseAnAccount(customer, "Vilket konto vill du ta ut pengar ifrån");
            Console.WriteLine("Hur mycket vill du ta ut?");
            decimal amount = Helper_Methods.ReadDecimal("Summa: ");
            ChosenAccount.Withdraw(amount);

            //Felix
            //Visa konton
            //Välj
            //Hur mycket
        }

        public static void HandleAddAccount(PrivateCustomer customer, Bank bank) { 
            //Felix
            //Vilket konto vill du skapa
            //1. PrivatoKonto
            //2. Sparkonto
            //Vilket namn vill du ha på kontot
            //Vilken valuta ska kontot ha
        }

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
        

        public static void HandleShowTransactions(PrivateCustomer customer, Bank bank) { 
            bank.TransactionManagement.ShowTransactions(customer);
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

            User? user = bank.UserManagement.CreateUser(username, pincode, role);

            if (user != null)
                Console.WriteLine("Användaren skapades!");
            else
                Console.WriteLine("Kunde inte skapa användaren.");
        }

        private static void HandleChangeUsername(Bank bank) {
            //Albion
            bank.UserManagement.ShowUsers();

            int userID = Helper_Methods.ReadInt("Ange användarens ID: ");

            Console.Write("Ange nytt användarnamn: ");
            string newUsername = Console.ReadLine() ?? "";

            bool success = bank.UserManagement.ChangeUsername(userID, newUsername);

            if (success)
            {
                Console.WriteLine("Användarnamnet har ändrats!");
            }

            else
            {
                Console.WriteLine("kunde inte ändra användarnamn!");  
            }
        }

        private static void HandleUpdateRates(Admin admin, Bank bank) { 
            //Theodor
        }

        public static void HandleShowUserTranscations(Bank bank)
        {
            List<User> users = bank.UserManagement.GetUsers();

            List<PrivateCustomer> customers = new List<PrivateCustomer>();

            foreach(User user in users)
            {
                if(user.GetType() == typeof(PrivateCustomer))
                {
                    customers.Add((PrivateCustomer)user);
                }
            }

            if(customers.Count > 0)
            {
                Console.WriteLine("Det finns inga kunder i systmet.");
            }
            Console.WriteLine("--- Välj en kund ---");
            for(int i = 0;i < customers.Count;i++)
            {
                Console.WriteLine($"{i + 1}. {customers[i].Username}");
            }

            int choice = Helper_Methods.ReadInt($"Välj (1-{customers.Count}): ", 1, customers.Count);

            PrivateCustomer chosenCustomer = customers[choice - 1];

            Console.WriteLine();

            bank.TransactionManagement.ShowTransactions(chosenCustomer);
        }
    }
}
