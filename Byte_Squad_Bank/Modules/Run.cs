using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Run
    {
        private Bank Byte_Squad_Bank = new Bank("Byte_Squad_Bank");
        
        public void run()
        {
            int FailedLogins = 0;
            int FailedLoginTimeout = 3;
            string enteredUsername;
            string enteredPinCode;
            while (true)
            {
                Console.Clear();
                BankLogo.ShowLogo();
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

                    if (Byte_Squad_Bank.UserManagement.CheckLogin(enteredUsername, enteredPinCode, out User LoggedInUser))
                    {
                        LoggedInUser.ResetPinAttemps();
                        FailedLogins = 0;
                        if (LoggedInUser.GetType() == typeof(Admin))
                        {
                            Menu.ShowAdminMenu((Admin)LoggedInUser, Byte_Squad_Bank);
                        }
                        if (LoggedInUser.GetType() == typeof(PrivateCustomer))
                        {
                            Menu.ShowCustomerMenu((PrivateCustomer)LoggedInUser, Byte_Squad_Bank);
                        }
              
                        break;
                    }
                    FailedLogins++;
                    Console.WriteLine("Fel användarnamn eller pinkod");
                    if (FailedLogins >= 3)
                    {
                        Console.WriteLine($"Du har använt upp dina 3 försök och är nu utelåst i {FailedLoginTimeout} minuter");
                        Thread.Sleep(TimeSpan.FromMinutes(FailedLoginTimeout));
                        FailedLogins = 0;
                        Console.WriteLine("Du har nu 3 till försök att logga in");
                    }
                    Helper_Methods.WaitForEnter();

                }
            }
        }
    }
}
