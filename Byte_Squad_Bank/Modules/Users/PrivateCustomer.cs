using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules.Users
{
    // En vanlig bankkund som ärver från User.
    public class PrivateCustomer : User
    {
        public PrivateCustomer(int userID, string username, string Pincode)
            : base(userID, username, Pincode)
        {

        }

        //sparar kundens alla lån så vi kan räkna ut tidigare skulder.
        public List<Loan> Loans { get; set; } = new List<Loan>();

    }
}
