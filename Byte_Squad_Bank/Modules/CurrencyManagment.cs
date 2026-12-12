using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;

namespace Byte_Squad_Bank.Modules
{

    //Currency Management Class
    // This class holds the exchange rate of all currencies to SEK in the RatesToSEK dictionary.
    //Methods:
    //Convert()
    //UpdateRate()
    //UpdateRates()
    public class CurrencyManagment
    {
        //Dictionary that holds the exchange rates to SEK. It has the code of a currency as the key and the exchange rate to SEK as the value.
        public Dictionary<string, decimal> RatesToSEK = new Dictionary<string, decimal>
        {
            {Currency.SEK.Code, 1m},
            {Currency.USD.Code, 10m},
            {Currency.EUR.Code, 11m},
        };

        private const string RateUpdateFile = "last_rate_update.txt";

        public DateTime LastRateUpdate { get; set; } = DateTime.MinValue;

        public void LoadRatesFromFile()
        {
            try
            {
                if (!File.Exists(RateUpdateFile))
                {
                    LastRateUpdate = DateTime.MinValue;
                    return;
                }

                string[] FileLines = File.ReadAllLines(RateUpdateFile);
                if (FileLines.Length == 0)
                {
                    LastRateUpdate = DateTime.MinValue;
                    return;
                }

                LastRateUpdate = DateTime.Parse(FileLines[0]);

                for (int i = 1; i < FileLines.Length; i++)
                {
                    string[] CurrencyParts = FileLines[i].Split(',');
                    if (CurrencyParts.Length == 2 && decimal.TryParse(CurrencyParts[1], out decimal rate))
                    {
                        RatesToSEK[CurrencyParts[0]] = rate;
                    }
                }
            }
            catch (Exception)
            {
                LastRateUpdate = DateTime.MinValue;
            }
        }

        public void SaveRatesToFile()
        {
            try
            {
                List<string> FileLines = new List<string>();
                FileLines.Add(LastRateUpdate.ToString());

                foreach (var currency in RatesToSEK)
                {
                    FileLines.Add($"{currency.Key},{currency.Value}");
                }

                File.WriteAllLines(RateUpdateFile, FileLines);
            }
            catch (Exception) { }
        }

        //The Convert() method is used to convert one currency to another.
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

        //The UpdateRate() method is used to update the exchange rate of a currency.
        //Parameters:
        // currency stands for the currency that you want to change the rate of.
        // Rate stands for the exchange rate that you want to change to.
        // Returns:
        // void
        public void UpdateRate(Currency currency, decimal Rate)
        {
            RatesToSEK[currency.Code] = Rate;
            LastRateUpdate = DateTime.Now;
            SaveRatesToFile();
        }
        //The UpdateRates() method is used to update the exchanges rates automatically through an API
        //No parameters
        //Returns:
        //The method returns true if fetching information from the API was a success otherwise it returns false.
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
                LastRateUpdate = DateTime.Now;
                SaveRatesToFile();
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
