using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Helper_Methods
    { 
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

        public static void WaitForEnter()
        {
            Console.WriteLine();
            Console.WriteLine("Klicka enter för att komma tillbaka");
            Console.ReadLine();
        }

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
    }
}
