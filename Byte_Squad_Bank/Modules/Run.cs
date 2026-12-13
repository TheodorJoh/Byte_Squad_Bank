using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    //Run class 
    //This the the class where all the code is executed.
    //The class only has one method which is the run() method which runs everything.

    //The class also has a login lockout that make it so that a user it locked out if they type their pincode or username wrong three times for 3 minutes.

    public class Run
    {
        private int FailedLogins = 0;
        private DateTime BankFailedLoginTimeout = DateTime.MinValue;
        private string enteredUsername = "";
        private string enteredPinCode = "";
        private Bank Byte_Squad_Bank = new Bank("Byte_Squad_Bank");
        
        public void run()
        {
            
            while (true)
            {
                Console.Clear();
                BankLogo.ShowLogo();
                if(DateTime.Now <  BankFailedLoginTimeout)
                {
                    TimeSpan RemainingTime = BankFailedLoginTimeout - DateTime.Now;
                    Console.WriteLine($"Du är utelåst i {RemainingTime.Minutes} minuter och {RemainingTime.Seconds} sekunder");
                    Helper_Methods.WaitForEnter();
                    Console.Clear();
                    continue;
                }
                Console.WriteLine();
                Console.WriteLine("Skriv in dina inloggningsuppgifter för att logga in!");
                while (true)
                {
                    Console.Write("Användarnamn: ");
                    enteredUsername = Console.ReadLine();
                    Console.Write("Pin-kod (4 siffror): ");
                    enteredPinCode = Console.ReadLine();
                    User user = Byte_Squad_Bank.UserManagement.FindUser(enteredUsername);
                    if(user != null && user.LockedOut)
                    {
                        if(DateTime.Now < user.LockedOutTime)
                        {
                            TimeSpan RemainingTime = user.LockedOutTime - DateTime.Now;
                            Console.WriteLine($"Du är utelåst från banken i {RemainingTime.Minutes} minuter och {RemainingTime.Seconds} sekunder");
                            Helper_Methods.WaitForEnter();
                            continue;
                        }
                        else
                        {
                            user.ResetPinAttemps();
                        }
                    }
                    Console.WriteLine("");

                    if (Byte_Squad_Bank.UserManagement.CheckLogin(enteredUsername, enteredPinCode, out User LoggedInUser))
                    {
                        LoggedInUser.ResetPinAttemps();
                        FailedLogins = 0;
                        if (LoggedInUser.GetType() == typeof(Admin))
                        {
                            TimeSpan TimeSinceLastUpdate = DateTime.Now - Byte_Squad_Bank.CurrencyManagment.LastRateUpdate;
                            if(TimeSinceLastUpdate.TotalDays >= 1)
                            {
                                Console.WriteLine($"Växelkursen behöver uppdateras! Den uppdaterades senast {TimeSinceLastUpdate.Days} dagar och {TimeSinceLastUpdate.Hours}");
                                Helper_Methods.WaitForEnter();
                            }
                            AdminMenu.ShowAdminMenu((Admin)LoggedInUser, Byte_Squad_Bank);
                        }
                        if (LoggedInUser.GetType() == typeof(PrivateCustomer))
                        {
                            CustomerMenu.ShowCustomerMenu((PrivateCustomer)LoggedInUser, Byte_Squad_Bank);
                        }
              
                        break;
                    }
                    FailedLogins++;
                    Console.WriteLine("Fel användarnamn eller pinkod");
                    if (FailedLogins >= 3)
                    {
                        BankFailedLoginTimeout = DateTime.Now.AddMinutes(3);
                        FailedLogins = 0;
                        break;
                    }
                    Helper_Methods.WaitForEnter();
                    Console.Clear();
                    BankLogo.ShowLogo();

                }
            }
        }
    }
}
