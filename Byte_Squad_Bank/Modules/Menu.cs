using System;
using System.Collections.Generic;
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

        public static void HandleShowAccounts(PrivateCustomer customer) 
        { 
          //Felix
        }

        public static void HandleTransferOwn(PrivateCustomer customer, Bank bank) { 
            //Theodor
            
        }

        public static void HandleTransferTo(PrivateCustomer SenderCustomer, Bank bank) 
        {
            User ReceivingCustomer;
            Console.WriteLine("--- Överföring till annan kund ---");
            while(true) { 
                Console.WriteLine("Skriv in användarnamnet på kunden du vill skicka pengar till!");
                Console.Write("Användarnamn: ");
                string Username = Console.ReadLine();
                ReceivingCustomer = bank.UserManagement.FindUser(Username);
                if(ReceivingCustomer == null)
                {
                    Console.WriteLine("Användare hittades inte");
                }
                else if(ReceivingCustomer.GetType() == typeof(Admin))
                {
                    Console.WriteLine("Kan bara skicka pengar till kunder");
                }
                else if(ReceivingCustomer == SenderCustomer)
                {
                    Console.WriteLine("Du kan inte skicka till dig själv");
                }
                else 
                {
                    break;       
                }
            }
            List<Account> SendersAccounts = User.GetAccounts(SenderCustomer);
            List<Account> ReceiversAccounts = User.GetAccounts(SenderCustomer);
            while(true) { 
                User.ShowAccounts(SenderCustomer);
                int AccountChoice = Helper_Methods.ReadInt("Vilket konto vill du skicka pengarna från?", 1, SendersAccounts.Count());
                Console.WriteLine("Hur mycket vill du skicka?");
                int amount = Helper_Methods.ReadInt("Antal: ");
                if (SendersAccounts[AccountChoice].Balance < amount)             
                {
                    Console.WriteLine("Du har inte tillräckligt med pengar på detta konto!");
                }
                else 
                {
                    SendersAccounts[AccountChoice].Withdraw(amount);
                    ReceiversAccounts[0].Deposit(amount);
                    break;
                }
            }


            //Theodor
        }

        public static void HandleDeposit(PrivateCustomer customer) { 
          //Felix
        }

        public static void HandleWithdraw(PrivateCustomer customer) { 
            //Felix
        }

        public static void HandleAddAccount(PrivateCustomer customer, Bank bank) { 
            //Felix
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
