using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Menu
    {
        public void ShowCustomerMenu(PrivateCustomer customer)
        {
            int menuChoice;
            Console.Clear();
            Console.WriteLine($"Välkommen {customer.Username}");
            while (true)
            {
                Console.WriteLine("1. Se dina konton och saldon");
                Console.WriteLine("2. Gör en överföring mellan konton");
                Console.WriteLine("3. Gör en överföring till annan kund");
                Console.WriteLine("4. Sätt in pengar");
                Console.WriteLine("5. Ta ut pengar");
                Console.WriteLine("6. Skapa nytt konto");
                Console.WriteLine("7. Ta ett lån");
                Console.WriteLine("8. Se transaktioner");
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
                switch (menuChoice)
                {
                    //
                    case 1:
                        Console.Clear();
                        //ShowAccounts();
                        break;
                    case 2:
                        Console.Clear();
                        //TransferToAccount
                        break;
                    case 3:
                        Console.Clear();
                        //TransferToCustomer
                        break;
                    case 4:
                        Console.Clear();
                        //DepositMoney()
                        break;
                    case 5:
                        Console.Clear();
                        //WithdrawMoney()
                        break;
                    case 6:
                        Console.Clear();
                        //CreateAccunt()
                        break;
                    case 7:
                        Console.Clear();
                        //TakeLoan()
                        break;
                    case 8:
                        Console.Clear();
                        //ShowTransactions()
                        break;
                    //
                    // Case 9 logs the user out, resetting them back into the login loop.
                    case 9:
                        Console.Clear();
                        //Logout()
                        return;
                    default:
                        break;
                }
            }
        }
            
        public void ShowAdminMenu(Admin admin)
        {
            int menuChoice;
            Console.Clear();
            Console.WriteLine($"Välkommen {Admin.Username}");
            while (true)
            {
                Console.WriteLine("1. Skapa ny användare");
                Console.WriteLine("2. Uppdatera växelkursen");
                Console.WriteLine("3. Logga ut");
                while (true)
                {
                    Console.Write("Välj (1-3): ");
                    try
                    {
                        menuChoice = Int32.Parse(Console.ReadLine());
                        if (menuChoice < 1 || menuChoice > 3)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        break;
                    }
                    catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                    catch (ArgumentOutOfRangeException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer mellan 1-3"); }
                    catch (OverflowException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer mellan 1-3"); }
                }
                Console.WriteLine("");
                //Calls the method that matches the users choice.
                switch (menuChoice)
                {
                    //
                    case 1:
                        Console.Clear();
                        //CreatePrivateCustomer()
                        break;
                    case 2:
                        Console.Clear();
                        //UpdateRates()
                        break;
                    case 9:
                        Console.Clear();
                        //Logout()
                        return;
                    default:
                        break;
                }
            }
        }

        public void ShowOwnerMenu(SystemOwner owner)
        {

        }
    }
}
