using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Currency
    {
        public static Currency SEK = new Currency("SEK", "Swedish Crowns");
        public static Currency EUR = new Currency("EUR", "Euro");
        public static Currency USD = new Currency("USD", "Dollar");

        public static List<Currency> AllCurrencies = new List<Currency> { SEK, EUR, USD };

        public string Code { get; }
        public string Name { get; }
        public Currency(string code, string name)
        {
            Code = code;
            Name = name;
        }

    }
}
