using System;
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
            if(input == null || input == "")
            {
                return false;
            }
            foreach(char c in input)
            {
                if(c == ' ')
                {
                    return false;
                }
            }
            return true;
        }
    }
    }
