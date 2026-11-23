using Byte_Squad_Bank.Modules;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Byte_Squad_Bank
{
    internal class AdministrationV2
    {

        public List<int> IDList = new List<int>();
        public List<string> PasswordList = new List<string>();
        public List<string> UserNameList = new List<string>();

        public void AdminOptions()
        {

            AdministrationV2 admin = new AdministrationV2();

            //admin.IDList = IDList;

            IDList.Add(0);
            IDList.Add(1);

            PasswordList.Add("password");
            PasswordList.Add("kek");

            UserNameList.Add("username");
            UserNameList.Add("pepe");

            Console.WriteLine("" + IDList[0] + " " + PasswordList[0] + " " + UserNameList[0]);


            int makeWhileWork = 0;

            while (makeWhileWork == 0)
            {
                Console.WriteLine("Hello what do you want to do?");
                Console.WriteLine("1: add a new user");
                Console.WriteLine("2: Edit a existing user");
                Console.WriteLine("3: delet a user");
                Console.WriteLine("4: Show all users");
                Console.WriteLine("5: Exit");
                string desition = Console.ReadLine();

                switch (desition)
                {

                    case "1":



                        Console.WriteLine("User name");

                        string NewName = Console.ReadLine();

                        Console.WriteLine("Password");
                        string NewPassword = Console.ReadLine();

                        int newID = IDList.Count;
                        Console.WriteLine(newID);
                        
                        UserNameList.Add(NewName);
                        PasswordList.Add(NewPassword);
                        IDList.Add(newID);


                        break;

                    case "2":

                        Console.WriteLine("which user do you want to edit?");

                        int ShowNummber = IDList.Count;

                       // Console.WriteLine(ShowNummber);

                        for (int i = 0; i < ShowNummber; i++)
                        {

                            Console.WriteLine("Username: " + UserNameList[i] + "Password: " + PasswordList[i] + "ID: " + IDList[i]);

                        }

                        int EditUser = int.Parse(Console.ReadLine());


                        if (EditUser >= ShowNummber)
                        {


                            Console.WriteLine("The user ID do not exist");
                            break;

                        }


                        else if (EditUser < 0)
                        {

                            Console.WriteLine("The user ID do not exist");
                            break;

                        }

                        else
                        {
                            string EditUserName = Console.ReadLine();
                            string EditPassword = Console.ReadLine();

                            UserNameList.Remove(UserNameList[EditUser]);
                            PasswordList.Remove(PasswordList[EditUser]);
                            IDList.Remove(IDList[EditUser]);

                            UserNameList.Add(EditUserName);
                            PasswordList.Add(EditPassword); 
                            IDList.Add(EditUser);


                        }


                        break;

                    case "3":

                        Console.WriteLine("which user do you want to delete?");

                        ShowNummber = IDList.Count;

                        Console.WriteLine(ShowNummber);

                        for (int i = 0; i < ShowNummber; i++)
                        {

                            Console.WriteLine("Username: " + UserNameList[i] + "Password: " + PasswordList[i] + "ID: " + IDList[i]);

                        }

                        int DeleteUser = int.Parse(Console.ReadLine());


                        if (DeleteUser >= ShowNummber) 
                        {


                            Console.WriteLine("The user ID do not exist");
                            break;
                        
                        }


                        else if (DeleteUser < 0) 
                        {

                            Console.WriteLine("The user ID do not exist");
                            break;

                        }

                        else 
                        {

                            UserNameList.Remove(UserNameList[DeleteUser]);
                            PasswordList.Remove(PasswordList[DeleteUser]);
                            IDList.Remove(IDList[DeleteUser]);



                        }


                        break;

                    case "4":

                        ShowNummber = IDList.Count;

                        Console.WriteLine(ShowNummber);

                        for (int i = 0; i < ShowNummber; i++)
                        {

                            Console.WriteLine("Username: " + UserNameList[i] + "Password: " + PasswordList[i] + "ID: " + IDList[i]);

                        }


                       // admin.ShowUsers();


                        break;

                    case "5":
                        makeWhileWork = 1;
                        break;

                    default:
                        Console.WriteLine("That is not a option");
                        break;

                }
            }
        
        
        
        }
    }
}
