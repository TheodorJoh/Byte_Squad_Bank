using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Byte_Squad_Bank.Modules
{
    //AdminMenu class
    //This class hold the menu for admins.
    //The class also holds all the handlers for methods concerning Admins.
    //Methods:
    //ShowAdminMenu()
    //HandleShowusers()
    //HandleCreateUser()
    //HandleChangeUserName()
    //HandleUpdateRates()
    //HandleShowUsersTransactions()
    public class AdminMenu
    {
        //The ShowAdminMenu() method is used to print the admin menu.
        //Parameters:
        // admin stands for the admin who you are showing the menu for and will be used by other methods later.
        // bank stands for the bank object which basically holds all the objects through its dependencies.
        // Returns:
        // void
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
                Console.WriteLine("5. Visa växelkurser");
                Console.WriteLine("6. Ändra användarnamn");
                Console.WriteLine("7. Logga ut");
                menuChoice = Helper_Methods.ReadInt("Välj (1-7): ", 1, 7);
                Console.WriteLine("");
                //Calls the method that matches the users choice.
                Console.Clear();
                switch (menuChoice)
                {
                    case 1:
                        HandleCreateUser(bank);
                        break;
                    case 2:
                        HandleUpdateRates(bank);
                        break;
                    case 3:
                        HandleShowUsers(bank);
                        break;
                    case 4:
                        HandleShowUserTranscations(bank);
                        break;
                    case 5:
                        HandleShowRates(bank);
                        break;
                    case 6:
                        //case 6 lets the admin change a users username
                        HandleChangeUsername(bank);
                        break;
                    case 7:
                        // Case 5 logs the user out, resetting them back into the login loop.
                        return;
                    default:
                        break;
                }
                Helper_Methods.WaitForEnter();
            }
        }
        //The HandleShowUsers() method is used to print a list of all the users.
        //Parameters:
        // bank stands for the bank object which is used here for the UserManagement dependency.
        // Returns:
        // void
        private static void HandleShowUsers(Bank bank)
        {
            bank.UserManagement.ShowUsers();
        }

        //The HandleCreateUser() method is used for the admin to create new users.
        //Parameters:
        // bank stands for the bank object which is used here for the UserManagement dependency.
        // Returns:
        // void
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

            string? choice = Console.ReadLine();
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

        //The HandleChangeUsername() method is used for the admin to change a users username.
        //Parameters:
        // bank stands for the bank object which is used here for the UserManagement dependency.
        // Returns:
        // void
        private static void HandleChangeUsername(Bank bank)
        {
            //Albion

            // Visar alla användare så att admin kan välja rätt id
            bank.UserManagement.ShowUsers();

            int userID = Helper_Methods.ReadInt("Ange användarens ID: ");

            Console.Write("Ange nytt användarnamn: ");
            string newUsername = Console.ReadLine() ?? "";

            // använder befintlig användarhantering för att ändra namnet 
            bool success = bank.UserManagement.ChangeUsername(userID, newUsername);

            if (success)
            {
                Console.WriteLine("Användarnamnet har ändrats!");
            }
            else
            {
                Console.WriteLine("Kunde inte ändra användarnamnet!");
            }
        }

        //The HandleUpdateRates() method is for updating the exchange rates auotmatically through an API or if that fails manually.
        //Parameters:
        // bank stands for the bank object which is used here for the CurrencyManagement and the AccountManamgement dependency.
        // Returns:
        // void
        private static void HandleUpdateRates(Bank bank)
        {
            if (bank.CurrencyManagment.UpdateRates())
            {
                Console.WriteLine("--- Updaterade växelkurser (till SEK) ---");
                Console.WriteLine($"SEK - {bank.CurrencyManagment.RatesToSEK[Currency.SEK.Code]}");
                Console.WriteLine($"EURO - {bank.CurrencyManagment.RatesToSEK[Currency.EUR.Code]}");
                Console.WriteLine($"USD - {bank.CurrencyManagment.RatesToSEK[Currency.USD.Code]}");
            }
            else
            {
                Console.WriteLine("Updatering av växelkurser gick fel på grund av API");
                Console.WriteLine("Skriv in växelkurserna manuellt");
                Console.WriteLine();
                bank.CurrencyManagment.UpdateRate(Currency.EUR, Helper_Methods.ReadDecimal("Input the new exchange rate for EUR TO SEK: "));
                bank.CurrencyManagment.UpdateRate(Currency.USD, Helper_Methods.ReadDecimal("Input the new exchange rate for USD TO SEK: "));
            }
        }

        public static void HandleShowRates(Bank bank)
        {
            Console.WriteLine("--- Växelkurser (till SEK)---");
            Console.WriteLine($"SEK - {bank.CurrencyManagment.RatesToSEK[Currency.SEK.Code]}");
            Console.WriteLine($"EURO - {bank.CurrencyManagment.RatesToSEK[Currency.EUR.Code]}");
            Console.WriteLine($"USD - {bank.CurrencyManagment.RatesToSEK[Currency.USD.Code]}");
            if(bank.CurrencyManagment.LastRateUpdate == DateTime.MinValue)
            {
                Console.WriteLine("Växelkursen har aldrig blivit uppdaterad");
            }
            else
            {
                Console.WriteLine($"Senast uppdaterade: {bank.CurrencyManagment.LastRateUpdate.ToString()} ");
            }
        }

        //The HandleShowTransactions() method is used for the admin to show a specific users transactions.
        //Parameters:
        // bank stands for the bank object which is used here for the UserManagement and TransactionManagement dependency.
        // Returns:
        // void
        public static void HandleShowUserTranscations(Bank bank)
        {
            List<User> users = bank.UserManagement.GetUsers();

            List<PrivateCustomer> customers = new List<PrivateCustomer>();

            foreach (User user in users)
            {
                if (user.GetType() == typeof(PrivateCustomer))
                {
                    customers.Add((PrivateCustomer)user);
                }
            }

            if (customers.Count > 0)
            {
                Console.WriteLine("Det finns inga kunder i systmet.");
            }
            Console.WriteLine("--- Välj en kund ---");
            for (int i = 0; i < customers.Count; i++)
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
