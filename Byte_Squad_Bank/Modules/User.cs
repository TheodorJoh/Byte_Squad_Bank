using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Byte_Squad_Bank.Modules
{
    internal class User
    {

        public string UserName { get; set; }
        //public List<string> UserNameList { get; set; }

        public int ID { get; set; }
        //public List<int> ID { get; set; }
        public string Password { get; set; }
        //public List<string> Password { get; set; }


        public User(string username, int id, string password) 
        { 
        
            UserName = username;
            ID = id;
            Password = password;
        
        }


    }
}
