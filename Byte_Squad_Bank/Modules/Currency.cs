using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    //Currency class
    // This class constructor for this class has two parameter a string for the code of the currency and a string for the name of the currency.
    // The three currencies SEK, EUR and USD are automatically created when starting the app.
    // If you ever want to reach one of them you just have to write for example Currency.SEK.Code if you want the code for the swedish Crowns.
    public class Currency
    {
        public static Currency SEK = new Currency("SEK", "Swedish Crowns");
        public static Currency EUR = new Currency("EUR", "Euro");
        public static Currency USD = new Currency("USD", "Dollar");

        //Used for itterating over them when changing all the currencies in the UpdateRates API.
        public static List<Currency> AllCurrencies = new List<Currency> { SEK, EUR, USD };

        //Every currency has a code such as SEK.
        public string Code { get; }
        //Every currency has a name such as Swedish Crowns.
        public string Name { get; }
        public Currency(string code, string name)
        {
            Code = code;
            Name = name;
        }

    }
}
