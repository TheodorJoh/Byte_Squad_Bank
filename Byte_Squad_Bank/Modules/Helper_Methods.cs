using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // Helper_Methods class
    //This class is the place where all the helper methods are located.
    // Methods:
    // ReadInt() + 1 overload
    // ReadDecimal() + 1 overload
    // The WaitForEnter() 
    // NoSpacesAndNull 
    // CheckPincode() 
    public class Helper_Methods
    {

        // ReadInt() is a method used to read user input for Integer and it has error handiling.
        // Parameters:
        // AskedFor is a string that prompts the user for their input.
        // Min is a integer that is used as a check so that the user does not input something that is outside that range.
        // Max is a integer that is used as a check so that the user does not input something that is outside that range.
        // Returns:
        // A integer that the user inputed correctely

        public static int ReadInt(string AskedFor, int Min, int Max)
        {
            int Input;
            while (true)
            {
                Console.Write(AskedFor);
                try
                {
                    Input = Int32.Parse(Console.ReadLine());
                    if (Input < Min || Input > Max)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    break;
                }
                catch (ArgumentNullException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (ArgumentOutOfRangeException) { Console.WriteLine($"Ogiltigt val, var snäll och skriv in ett nummer mellan {Min}-{Max}"); }
                catch (OverflowException) { Console.WriteLine($"Ogiltigt val, var snäll och skriv in ett nummer mellan {Min}-{Max}"); }
            }
            return Input;
        }

        // ReadInt() is a method used to read user input for Integer and it has error handiling.
        // Parameters:
        // AskedFor is a string that prompts the user for their input.
        // Returns:
        // A integer that the user inputed correctely

        public static int ReadInt(string AskedFor)
        {
            int Input;
            while (true)
            {
                Console.Write(AskedFor);
                try
                {
                    Input = Int32.Parse(Console.ReadLine());
                    break;
                }
                catch (ArgumentNullException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (OverflowException) { Console.WriteLine("Ogiltigt val, numret är för stort!"); }
            }
            return Input;
        }
        // ReadDecimal() is a method used to read user input for decimal and it has error handiling.
        // Parameters:
        // AskedFor is a string that prompts the user for their input.
        // Min is a decimal that is used as a check so that the user does not input something that is outside that range.
        // Max is a decimal that is used as a check so that the user does not input something that is outside that range.
        // Returns:
        // A decimal that the user inputed correctely

        public static decimal ReadDecimal(string AskedFor, int Min, int Max)
        {
            decimal Input;
            while (true)
            {
                Console.Write(AskedFor);
                try
                {
                    Input = decimal.Parse(Console.ReadLine());
                    if (Input < Min || Input > Max)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    break;
                }
                catch (ArgumentNullException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (ArgumentOutOfRangeException) { Console.WriteLine($"Ogiltigt val, var snäll och skriv in ett nummer mellan {Min}-{Max}"); }
                catch (OverflowException) { Console.WriteLine($"Ogiltigt val, var snäll och skriv in ett nummer mellan {Min}-{Max}"); }
            }
            return Input;
        }

        // ReadDecimal() is a method used to read user input for decimal and it has error handiling.
        // Parameters:
        // AskedFor is a string that prompts the user for their input.
        // Returns:
        // A decimal that the user inputed correctely
        public static decimal ReadDecimal(string AskedFor)
        {
            decimal Input;
            while (true)
            {
                Console.Write(AskedFor);
                try
                {
                    Input = decimal.Parse(Console.ReadLine());
                    break;
                }
                catch (ArgumentNullException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (FormatException) { Console.WriteLine("Ogiltigt val, var snäll och skriv in ett nummer!"); }
                catch (OverflowException) { Console.WriteLine("Ogiltigt val, numret är för stort!"); }
            }
            return Input;
        }
        //WaitForEnter() is method that is used to wait for enter by just reading any key from the console.
        public static void WaitForEnter()
        {
            Console.WriteLine();
            Console.WriteLine("Klicka enter för att komma tillbaka");
            Console.ReadLine();
        }

        // NoSpacesAndNull is a method that is used to check if a string has any spaces or null.
        // Parameters:
        // input is the string that will be checked.
        // Returns:
        // returns true if the string has null or spaces and false if it is correct.
        public static bool NoSpacesAndNull(string input)
        {
            if (input == null || input == "")
            {
                return false;
            }
            foreach (char c in input)
            {
                if (c == ' ')
                {
                    return false;
                }
            }
            return true;
        }

        // CheckPincode() is a method that is used to confirm an action of a logged in user through a pincode check.
        // Parameters:
        // user is a User type and it is used to check the pincode of the customer.
        // Returns:
        // Returns true if the user correctely logs in and false otherwise.

        public static bool CheckPincode(User user)
        {
            while(true)
            {
                Console.Write("skriv in din pinkod för att fortsätta: ");
                string enteredPincode = Console.ReadLine();

                if (enteredPincode == user.Pincode)
                {
                    user.ResetPinAttemps();
                    return true;
                }

                user.AddFailedPinAttempt();
                if(user.LockedOut)
                {
                    Console.WriteLine("Du har använt dina tre försök och är nu utelåst i 3 minuter!");
                    return false;
                }
                Console.WriteLine("Fel pinkod, försök igen!");

            }
        }
        //The different type of TheRightAmount methods is used for the different types of deposits and withdrawals,
        //with one they are used with can be determined with the last letter of the method name. 

        //TheRightAmountD also checks if the user has money on any of their accounts.
        //If they don't they will get a message and be asked to come back when they have money.
        //It also has other safety checks like if the user is asking to take out a negative.

        public static decimal TheRightAmountD(decimal AccountBalance) 
        {

            
            while (true)
            {

                decimal SafteNumber = 0;

                if (AccountBalance == 0)
                {

                    Console.WriteLine("Jag är ledsen du är för fattig, kom tillbaka när du är lite hmmm.. RIKARE.");

                    return SafteNumber;


                }

                Console.WriteLine("Hur mycket vill du ta ut?");

                decimal amount = Helper_Methods.ReadDecimal("Summa: ");


                if (amount < 0)
                {
                    Console.WriteLine("Cant inte ta ut ett negativt");

                    continue;
                }

                if (amount > AccountBalance)
                {
                    Console.WriteLine("Kan inte ta ut mer än vad du har");
                    continue;
                }

                return amount;
                
            }

            
        
        }

        public static decimal TheRightAmountW(decimal AccountBalance)
        {


            while (true)
            {

                decimal amount = Helper_Methods.ReadDecimal("Summa: ");


                if (amount < 0)
                {
                    Console.WriteLine("Kan inte ta ut ett negativt");

                    continue;
                }

                return amount;

            }
        }
    }
}
