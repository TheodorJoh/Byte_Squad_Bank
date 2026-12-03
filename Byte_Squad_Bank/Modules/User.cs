using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // Detta är basklassen för alla användare i banken.
    // Vi använder abstract eftersom vi ska skapa olika typer av användare som ärver från User.
    public abstract class User
    {
        // Varje användare har ett eget ID och användarnamn.
        public int UserID { get; set; }
        public string Username { get; set; }

        public string Pincode { get; set; }


        private List<Account> _Accounts {  get; set; }
        public List<Account> Accounts { get { return _Accounts; } set { _Accounts = value; } }


        // Konstruktorn används när en ny användare skapas.
        // Den tar emot ID och användarnamn och sparar dem i objektet.
        public User(int userID, string username, string pincode)
        {
            UserID = userID;
            Username = username;
            Pincode = pincode;
        }

        // Metoden ändrar användarens nuvarande användarnamn till ett nytt.
        // Den kan användas av UserManagement när vi vill uppdatera en användare.
        public void ChangeUsername(string newUsername)
        {
            Username = newUsername;
        }

        public static void ShowAccounts(User customer)
        {
            if (customer.Accounts.Count > 0) 
            {
                Console.WriteLine("There are no accounts");
            }
            foreach (Account account in customer.Accounts)
            {
                Console.WriteLine($"1. {account.Name} - {account.Balance}");
            }
        }

        public static List<Account> GetAccounts(User customer)
        {
            return customer.Accounts;
        }
    }
}
