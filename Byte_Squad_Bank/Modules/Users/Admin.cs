using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Users
{
    // Administratören ärver från User.
    public class Admin : User
    {
        public Admin(int userID, string username, string Pincode)
            : base(userID, username, Pincode)
        {
        }
    }
}
