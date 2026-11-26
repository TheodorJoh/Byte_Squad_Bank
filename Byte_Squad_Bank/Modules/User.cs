using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Byte_Squad_Bank.Modules
{
    internal class User
    {


        public List<int> IDList = new List<int>();
        public List<string> PasswordList = new List<string>();
        public List<string> UserNameList = new List<string>();

       // public string UserName { get; set; }
        //public List<string> UserNameList { get; set; }

        //public int ID { get; set; }
        //public List<int> ID { get; set; }
        //public string Password { get; set; }
        //public List<string> Password { get; set; }


        //public User(string username, int id, string password) 
        //{ 
        
        //    UserName = username;
        //    ID = id;
        //    Password = password;
        
        //}

        public void creatNewUser() 
        {
            while (true)
            {
                Console.WriteLine("User name");

                string NewName = Console.ReadLine();

                Console.WriteLine("Password");
                string NewPassword = Console.ReadLine();

                int newID = IDList.Count;

                int ShowNummber = IDList.Count;
                int stop = 0;

                for (int i = 0; i < ShowNummber; i++)
                {

                    if (NewName == UserNameList[i] || NewPassword == PasswordList[i])
                    {

                        Console.WriteLine("The password or username alrady exists");
                        stop = 67;

                        break;

                    }

                }

                for (int i = 0; i < ShowNummber; i++)
                {

                    if (i != IDList[i])
                    {

                        newID = i;

                        IDList.Insert(newID, newID);
                        UserNameList.Insert(newID, NewName);
                        PasswordList.Insert(newID, NewPassword);
                        stop = 67;
                        break;

                    }

                }


                if (stop == 67)
                {

                    break;

                }

                UserNameList.Add(NewName);
                PasswordList.Add(NewPassword);
                IDList.Add(newID);
                break;
            }

        }

    }
}
