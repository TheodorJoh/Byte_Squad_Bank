using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class User
    {
        public string Username {  get; set; }
        public string Pincode { get; set; }

        public User(string username, string pincode)
        {
            Username = username;
            Pincode = pincode;
        }

        public bool CheckPincode(string enteredPincode)
        {
            return Pincode == enteredPincode;
        }
    }

    public class Admin
    {
        public string Username { get; set; }
        public string Pincode { get; set; }



        public Admin(string username, string pincode)
        {
            Username = username;
            Pincode = pincode;
        }

        public bool CheckPincode(string enteredPincode)
        {
            return Pincode == enteredPincode;
        }
    }


}
