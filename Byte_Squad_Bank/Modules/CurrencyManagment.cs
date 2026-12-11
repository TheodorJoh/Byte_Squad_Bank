using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Byte_Squad_Bank.Modules
{

    //Currency Management Class
    // This class holds the exchange rate of all currencies to SEK in the RatesToSEK dictionary.
    //Methods:
    //Convert()
    //UpdateRate()
    public class CurrencyManagment
    {
        //Dictionary that holds the exchange rates to SEK. It has the code of a currency as the key and the exchange rate to SEK as the value.
        public Dictionary<string, decimal> RatesToSEK = new Dictionary<string, decimal>
        {
            {Currency.SEK.Code, 1m},
            {Currency.USD.Code, 10m},
            {Currency.EUR.Code, 11m},
        };

        //This method is used to convert one currency to another.
        //Parameters:
        // Amount is a decimal that stands for the amount that needs to be converted.
        // fromCurrency is a currency that stands for the currency that you want to convert from.
        // fromCurrency is a currency that stands for the currency that you want to convert to.
        // Returns:
        // The method returns the converted amount.
        public decimal Convert(decimal Amount, Currency fromCurrency, Currency toCurrency)
        {
            decimal result = (Amount * RatesToSEK[fromCurrency.Code]) / RatesToSEK[toCurrency.Code];
            return Math.Round(result, 2);
        }

        //This method is used to update the exchange rate of a currency.
        //Parameters:
        // currency stands for the currency that you want to change the rate of.
        // Rate stands for the exchange rate that you want to change to.
        // Returns:
        // void
        public void UpdateRate(Currency currency, decimal Rate)
        {
            RatesToSEK[currency.Code] = Rate;
        }
    }
}
