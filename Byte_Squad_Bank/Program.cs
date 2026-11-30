using Byte_Squad_Bank.Modules;

namespace Byte_Squad_Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Administration admin = new Administration();

            admin.AdminOptions();


            Console.WriteLine("Hello, World!");
        }
    }
}
