using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // En vanlig bankkund som ärver från User.
    public class PrivateCustomer : User
    {
        public PrivateCustomer(int userID, string username, string Pincode)
            : base(userID, username, Pincode)
        {

        }

        // sparar kundens skuld när kunden tar lån
        public decimal TotalDebt { get; set; }

    }
}
