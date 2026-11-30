using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Menu
    {

        public void ShowAccounts() { }
        public void TransferOwn() { }
        public void TransferToCustomer() { }
        public void Deposit() { }
        public void Withdraw() { }
        public static void ShowCustomerMenu(User customer)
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
                        //ShowAccounts();
                        break;
                    case 2:
                        //TransferToAccount
                        break;
                    case 3:
                        //TransferToCustomer
                        break;
                    case 4:
                        //DepositMoney()
                        break;
                    case 5:
                        //WithdrawMoney()
                        break;
                    case 6:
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
            }
        }
            
        public static void ShowAdminMenu(Admin admin)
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
                    Console.Write("Välj (1-3): ");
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
                        //CreatePrivateCustomer()
                        break;
                    case 2:
                        //UpdateRates()
                        break;
                    case 3:
                        //Logout()
                        return;
                    default:
                        break;
                }
                Helper_Methods.WaitForEnter();
            }
        }
    }
}
