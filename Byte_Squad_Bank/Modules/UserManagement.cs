using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class UserManagement
    {
        private List<User> users = new List<User>();

        private int nextUserID = 1;

        public bool CheckLogin(string username, string pincode, out User? user)
        {
            foreach (User LoopUser in users)
            {
                if (LoopUser.Username == username && LoopUser.Pincode == pincode)
                {
                    user = LoopUser;
                    return true;
                }
            }
            user = null;
            return false;
        }
        public User? CreateUser(string username, string pincode, string role)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            username = username.Trim();

            // kollar så att användarnamnet inte redan finns
            foreach (User existingUser in users)
            {
                if (existingUser.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase))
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
                if (Customer.Username == username)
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
