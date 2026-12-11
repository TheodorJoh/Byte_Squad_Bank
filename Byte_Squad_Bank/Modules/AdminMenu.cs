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
                Console.WriteLine("4. Logga ut");
                menuChoice = Helper_Methods.ReadInt("Välj (1-5): ", 1, 5);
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
                        // Case 5 logs the user out, resetting them back into the login loop.
                        return;
                    default:
                        break;
                }
                Helper_Methods.WaitForEnter();
            }
        }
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

        private static void HandleChangeUsername(Bank bank)
        {
            //Albion
        }

        private static void HandleUpdateRates(Bank bank)
        {
            if (bank.CurrencyManagment.UpdateRates())
            {
                Console.WriteLine("--- Updated Exchange Rates to SEK ---");
                Console.WriteLine($"SEK - {bank.CurrencyManagment.RatesToSEK[Currency.SEK.Code]}");
                Console.WriteLine($"EURO - {bank.CurrencyManagment.RatesToSEK[Currency.EUR.Code]}");
                Console.WriteLine($"USD - {bank.CurrencyManagment.RatesToSEK[Currency.USD.Code]}");
            }
            else
            {
                Console.WriteLine("Updating exchange rates through the API failed");
                Console.WriteLine("Manually input the new exchange rates");
                Console.WriteLine();
                bank.CurrencyManagment.UpdateRate(Currency.EUR, Helper_Methods.ReadDecimal("Input the new exchange rate for EUR TO SEK: "));
                bank.CurrencyManagment.UpdateRate(Currency.USD, Helper_Methods.ReadDecimal("Input the new exchange rate for USD TO SEK: "));
            }
        }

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
