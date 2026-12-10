using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Byte_Squad_Bank.Modules
{

    //Add someway to write everything to files
    public class CurrencyManagment
    {
        public Dictionary<string, decimal> RatesToSEK = new Dictionary<string, decimal>
        {
            {Currency.SEK.Code, 1m},
            {Currency.USD.Code, 10m},
            {Currency.EUR.Code, 11m},
        };
        public decimal Convert(decimal Amount, Currency fromCurrency, Currency toCurrency)
        {
            decimal result = (Amount * RatesToSEK[fromCurrency.Code]) / RatesToSEK[toCurrency.Code];
            return Math.Round(result, 2);
        }

        public void UpdateRate(Admin ChangedBy, Currency currency, decimal Rate)
        {
            RatesToSEK[currency.Code] = Rate;
        }
        public bool UpdateRates()
        {
            try
            {
                using HttpClient client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(10);
                string json = client.GetStringAsync("https://open.er-api.com/v6/latest/SEK")
                                    .GetAwaiter().GetResult();

                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;

                if (root.GetProperty("result").GetString() != "success")
                {
                    return false;
                }
                JsonElement rates = root.GetProperty("rates");

                Dictionary<string, decimal> newRates = new Dictionary<string, decimal>();
                newRates["SEK"] = 1m;
                foreach (Currency currency in Currency.AllCurrencies)
                {
                    if (currency != Currency.SEK && rates.TryGetProperty(currency.Code, out JsonElement value))
                    {
                        decimal perSek = value.GetDecimal();
                        if (perSek <= 0)
                        {
                            return false;
                        }
                        newRates[currency.Code] = Math.Round(1m / perSek, 4);  
                    }
                }

                foreach (var pair in newRates)
                {
                    RatesToSEK[pair.Key] = pair.Value;
                }
                return true;
            }
            catch (Exception) { return false; }      
        }

    }
}
