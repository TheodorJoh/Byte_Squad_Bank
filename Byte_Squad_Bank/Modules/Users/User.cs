using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Users
{
    // this is the baseclass that every user inherit.
    // we use abstract to create multiple different types of users that inherit from User class
    public abstract class User
    {
        // every user has their own Username, ID and pin.
        public int UserID { get; set; }
        public string Username { get; set; }

        public string Pincode { get; set; }

        private int FailedPinAttemps { get; set; }

        public bool LockedOut { get; set; }

        public DateTime LockedOutTime { get; set; }

        public void AddFailedPinAttempt()
        {
            FailedPinAttemps++;
            if(FailedPinAttemps >= 3)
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


        //The constructor for creating a user is used when a new user is made so every user gets ID, Username and pincode
        //The construct takes the ID and username and saves them inside the object
        public User(int userID, string username, string pincode)
        {
            UserID = userID;
            Username = username;
            Pincode = pincode;
            FailedPinAttemps = 0;
            LockedOut = false;
        }

        // this method changes the users current username to a new one.
        // it can be used by usermanagement whenever we want to uppdate a user
        public void ChangeUsername(string newUsername)
        {
            Username = newUsername;
        }
    }
}
