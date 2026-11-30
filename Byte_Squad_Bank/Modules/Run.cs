using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Run
    {
        public void run()
        {
            Bank Byte_Squad_Bank = new Bank("Byte_Squad_Bank");
            Byte_Squad_Bank.AddAdmin("Anas", "123");
            Byte_Squad_Bank.AddUser("Theodor", "123");
            string enteredUsername;
            string enteredPinCode;
            while (true)
            {
                Console.WriteLine("Välkommen till Byte Squad Bank!!!");
                Console.WriteLine();
                Console.WriteLine("Skriv in dina inloggningsuppgifter för att logga in!");
                while (true)
                {
                    Console.Write("Användarnamn: ");
                    enteredUsername = Console.ReadLine();
                    Console.Write("Pin-kod (4 siffror): ");
                    enteredPinCode = Console.ReadLine();
                    Console.WriteLine("");

                    if (Byte_Squad_Bank.CheckAdminLogin(enteredUsername, enteredPinCode, out Admin LoggedInAdmin))
                    {
                        Menu.ShowAdminMenu(LoggedInAdmin);
                        break;
                    }
                    if (Byte_Squad_Bank.CheckUserLogin(enteredUsername, enteredPinCode, out User LoggedInUser))
                    {
                        Menu.ShowCustomerMenu(LoggedInUser);
                        break;
                    }

                    Console.WriteLine("Fel användarnamn eller pinkod");
                    Helper_Methods.WaitForEnter();

                }
            }
        }
    }
}
