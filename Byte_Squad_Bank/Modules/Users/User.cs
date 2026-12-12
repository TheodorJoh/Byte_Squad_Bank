using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Users
{
    // Detta är basklassen för alla användare i banken.
    // Vi använder abstract eftersom vi ska skapa olika typer av användare som ärver från User.
    public abstract class User
    {
        // Varje användare har ett eget ID och användarnamn.
        public int UserID { get; set; }
        public string Username { get; set; }

        public string Pincode { get; set; }

        private int FailedPinAttemps { get; set; }

        public bool LockedOut { get; set; }

        public DateTime LockedOutTime { get; set; }


        // Konstruktorn används när en ny användare skapas.
        // Den tar emot ID och användarnamn och sparar dem i objektet.
        public User(int userID, string username, string pincode)
        {
            UserID = userID;
            Username = username;
            Pincode = pincode;
            FailedPinAttemps = 0;
            LockedOut = false;
        }

        // Metoden ändrar användarens nuvarande användarnamn till ett nytt.
        // Den kan användas av UserManagement när vi vill uppdatera en användare.
        public void ChangeUsername(string newUsername)
        {
            Username = newUsername;
        }

        public void AddFailedPinAttempt()
        {
            FailedPinAttemps++;
            if (FailedPinAttemps >= 3)
            {
                LockedOut = true;
                LockedOutTime = DateTime.Now.AddMinutes(3);
            }
        }

        public void ResetPinAttemps()
        {
            FailedPinAttemps = 0;
            LockedOut = false;
            LockedOutTime = DateTime.MinValue;
        }
    }
}
