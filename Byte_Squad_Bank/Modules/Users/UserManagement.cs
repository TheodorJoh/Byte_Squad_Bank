using Byte_Squad_Bank.Modules.Accounts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Users
{
    public class UserManagement
    {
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
        public User? CreateUser(string username, string pincode, string role)
        {
            if (string.IsNullOrWhiteSpace(username) || !Helper_Methods.NoSpacesAndNull(pincode) || pincode.Length != 4 )
            {
                return null;
            }

            username = username.Trim();

            // kollar så att användarnamnet inte redan finns
            foreach (User existingUser in users)
            {
                if (existingUser.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase) || existingUser.Pincode == pincode)
                {
                    return null;
                }
            }

            User user;

            // Skapar rätt användartyp.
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

            // Sparar användaren och ökar ID till nästa gång.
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

        // Visar alla användare i listan.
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
        // ändrar användarnamnet för en användare
        public bool ChangeUsername(int userID, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
            {
                return false;
            }

            newUsername = newUsername.Trim();

            // Kontrollerar så att ingen annan har samma namn
            foreach (User user in users)
            {
                if (user.UserID != userID &&
                    user.Username.Equals(newUsername,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            // letar efter användaren med rätt id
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
