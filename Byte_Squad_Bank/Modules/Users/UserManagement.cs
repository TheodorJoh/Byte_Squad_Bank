using Byte_Squad_Bank.Modules.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Users
{
    public class UserManagement
    {
        //creates a new private list of users, a private accountmanagement class and transaction class.
        private List<User> users = new List<User>();

        private AccountManagement accountManagement;

        private TransactionManagement transactionManagement;

        private int nextUserID = 1;

        public UserManagement(AccountManagement accountManagement, TransactionManagement transactionManagement)
        {
            this.accountManagement = accountManagement;
            this.transactionManagement = transactionManagement;
        }

        public List<User> GetUsers()
        {
            return users;
        }

        public bool CheckLogin(string username, string pincode, out User? user)
        {
            user = null;
            if (!Helper_Methods.NoSpacesAndNull(username) || !Helper_Methods.NoSpacesAndNull(pincode)) {
                return false;
            }
            foreach (User LoopUser in users)
            {
                if (LoopUser.Username.ToLower() == username.ToLower() && LoopUser.Pincode == pincode)
                {
                    user = LoopUser;
                    return true;
                }
            }
            return false;
        }
        
        // checks if the username has any space, if the pincode has any null space, and if the pincode lenght matches the length of 4 
        public User? CreateUser(string username, string pincode, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || !Helper_Methods.NoSpacesAndNull(pincode) || pincode.Length != 4 )
            {
                return null;
            }

            username = username.Trim();

            // checks if the username already exists.
            foreach (User existingUser in users)
            {
                if (existingUser.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase) || existingUser.Pincode == pincode)
                {
                    return null;
                }
            }

            User user;

            // creates the right usertypes.  
            if (role == "Customer")
            {
                user = new PrivateCustomer(nextUserID, username, pincode);
            }
            else if (role == "Admin")
            {
                user = new Admin(nextUserID, username, pincode);
            }
            else
            {
                return null;
            }

            // saves the user and att the same time when a user is created adds a +1 to the ID.
            users.Add(user);
            nextUserID++;

            if (user.GetType() == typeof(PrivateCustomer))
            {
                transactionManagement.AddUserToTransactionList(user.UserID);
                accountManagement.AddUserToAccountsList(user.UserID);
                accountManagement.AddCheckingAccount((PrivateCustomer)user, "PrivatKonto", Currency.SEK);
            }

            return user;
        }

        // shows every user in the list
        public void ShowUsers()
        {
            Console.WriteLine("\n Alla användare");

            foreach (User user in users)
            {
                Console.WriteLine(
                    $"ID: {user.UserID} | Namn: {user.Username} | Roll: {user.GetType().Name}");
            }
        }
        public User? FindUser(string username)
        {
            foreach (User Customer in users)
            {
                if (Customer.Username.ToLower() == username.ToLower())
                {
                    return Customer;
                }
            }
            return null;
        }
        // Changes username, extra measures is taken when using isnullorwhitespace to check if there are any spaces.
        public bool ChangeUsername(int userID, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
            {
                return false;
            }

            newUsername = newUsername.Trim();

            // Loops and checks if another user has same Username,
            // string comparison helps with checking if the letters are spelt in the same exact way,
            // ordinalignorecase ensures that it does not destinguish between upper or lowercase.
            foreach (User user in users)
            {
                if (user.UserID != userID &&
                    user.Username.Equals(newUsername,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            // Loops and checks if user ID is True if not return False 
            foreach (User user in users)
            {
                if (user.UserID == userID)
                {
                    user.ChangeUsername(newUsername);
                    return true;
                }
            }

            return false;
        }


    }
}
