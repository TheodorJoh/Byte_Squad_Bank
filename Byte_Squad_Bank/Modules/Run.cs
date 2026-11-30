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
            string enteredUsername;
            int enteredPinCode;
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
                    try
                    {
                        enteredPinCode = Int32.Parse(Console.ReadLine());
                    }
                    catch (FormatException)
                    {
                        enteredPinCode = -1;
                    }
                    catch (OverflowException)
                    {
                        enteredPinCode = -1;
                    }
                    Console.WriteLine("");
                    if (Byte_Squad_Bank.CheckUserLogin(enteredUsername, enteredPinCode, out User LoggedInUser))
                    {

                    }

                    if (Byte_Squad_Bank.CheckAdminLogin(string username, string password, out Admin admin)) 
                    {

                    }
                }
            }
        }
    }
}
