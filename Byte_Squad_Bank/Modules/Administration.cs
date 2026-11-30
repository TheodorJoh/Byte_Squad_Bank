using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    internal class Administration : User
    {

        public void AdminOptions()
        {

            Administration Admin = new Administration();

            IDList.Add(0);
            IDList.Add(1);

            PasswordList.Add("password");
            PasswordList.Add("kek");

            UserNameList.Add("username");
            UserNameList.Add("pepe");

            int makeWhileWork = 0;

            string adminUserName = "admin";
            string adminPassword = "LetAdminWork";

            Console.WriteLine("AdminName: ");
            string loginAsadminUserName = Console.ReadLine();
            Console.WriteLine("password: ");
            string loginAsadminPassword = Console.ReadLine();

            if (adminUserName == loginAsadminUserName && adminPassword == loginAsadminPassword)
            {

                Console.WriteLine("You have loggin as Admin");

            }

            else
            {

                Console.WriteLine("Wrong password or admin name");
                makeWhileWork = 1;
            }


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

                        //Admin.creatNewUser();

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

                    case "2":

                        Console.WriteLine("which user do you want to edit?");

                        ShowNummber = IDList.Count;


                        for (int i = 0; i < ShowNummber; i++)
                        {

                            Console.WriteLine("|| Username: " + UserNameList[i] + " || Password: " + PasswordList[i] + " || ID: " + IDList[i]);

                        }

                        int EditUser = makeIntNotCrach();

                        bool ItWorks = false;

                        for (int i = 0; i < ShowNummber; i++)
                        {

                            if (EditUser == IDList[i]) 
                            {

                                ItWorks = true;


                            }

                        }

                        if (ItWorks == true) 
                        { 
                        
                        
                        }

                        else
                        {
                            Console.WriteLine("The user ID do not exist");
                            break;
                        }


                        string EditUserName = Console.ReadLine();
                            string EditPassword = Console.ReadLine();

                            for (int i = 0; i < ShowNummber; i++)
                            {

                                if (EditUserName == UserNameList[i] || EditPassword == PasswordList[i])
                                {

                                    Console.WriteLine("The password or username alrady exists");

                                    break;

                                }

                            }


                        for (int i = 0; i < ShowNummber; i++)
                        {

                            if (EditUser == IDList[i])
                            {

                                UserNameList.Remove(UserNameList[i]);
                                PasswordList.Remove(PasswordList[i]);
                                IDList.Remove(IDList[i]);

                                IDList.Insert(i, EditUser);
                                UserNameList.Insert(i, EditUserName);
                                PasswordList.Insert(i, EditPassword);
                                
                                break;

                            }

                        }

                        break;

                    case "3":

                        Console.WriteLine("which user do you want to delete?");

                        ShowNummber = IDList.Count;

                        Console.WriteLine(ShowNummber);

                        for (int i = 0; i < ShowNummber; i++)
                        {

                            Console.WriteLine("|| Username: " + UserNameList[i] + " || Password: " + PasswordList[i] + " || ID: " + IDList[i]);

                        }

                        int DeleteUser = makeIntNotCrach();

                        int LastItemInIDlist = IDList.Last();

                        if (DeleteUser > LastItemInIDlist)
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
                            for (int i = 0; i < ShowNummber; i++)
                            {

                                if (DeleteUser == IDList[i])
                                {

                                    UserNameList.Remove(UserNameList[i]);
                                    PasswordList.Remove(PasswordList[i]);
                                    IDList.Remove(IDList[i]);

                                    break;

                                }

                            }

                        }

                        break;

                    case "4":

                        ShowNummber = IDList.Count;

                        Console.WriteLine("The nummber of users: " + ShowNummber);

                        for (int i = 0; i < ShowNummber; i++)
                        {

                            Console.WriteLine("|| Username: " + UserNameList[i] + " || Password: " + PasswordList[i] + " || ID: " + IDList[i]);

                        }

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


        public int makeIntNotCrach() 
        {


            string incert = Console.ReadLine();

            bool nodecimal;
            int NewInt;
            nodecimal = int.TryParse(incert, out NewInt);

            if (NewInt == 0) 
            {
            
            NewInt = -1;
            
            
            }

            if (incert == "0") 
            {

                NewInt = 0;


            }


            return NewInt;

        }




    }
}
