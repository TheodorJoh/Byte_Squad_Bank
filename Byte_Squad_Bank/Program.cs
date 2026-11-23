using Byte_Squad_Bank.Modules;

namespace Byte_Squad_Bank
{
    internal class Program
    {
        static void Main(string[] args)
        {


            AdministrationV2 admin = new AdministrationV2();

            admin.AdminOptions();


            Console.WriteLine("Hello, World!");
        }
    }
}
