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
                //Skapar en client
                using HttpClient client = new HttpClient();
                //Får 10 sekunder på sig
                client.Timeout = TimeSpan.FromSeconds(10);

                // Hämtar kurserna med kronor som bas
                string json = client.GetStringAsync("https://open.er-api.com/v6/latest/SEK")
                                    .GetAwaiter().GetResult();
                // Gör om texten till ett objekt
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;

                //Api skickar antingen skickar success under result om allt gick bra.
                if (root.GetProperty("result").GetString() != "success")
                {
                    //Annars fail
                    return false;
                }
                //Hur mycket man får för en krona
                JsonElement rates = root.GetProperty("rates");

                //Skapar temp dictionary som nya ska ligga i.
                Dictionary<string, decimal> newRates = new Dictionary<string, decimal>();
                //Sätter sek till 1. 
                newRates["SEK"] = 1m;
                //Går igenom alla currencies
                foreach (Currency currency in Currency.AllCurrencies)
                {
                    //Hoppar över kronan och tar med de valor vi vill ha.
                    if (currency != Currency.SEK && rates.TryGetProperty(currency.Code, out JsonElement value))
                    {
                        //Får ut hur mycket vi ska ha per krona.
                        decimal perSek = value.GetDecimal();
                        //Kollar så det inte är minderän 0 för då har något gått fel.
                        if (perSek <= 0)
                        {
                            return false;
                        }
                        //Vänder på det så vi får hur mycket en krona är värda av dem och sen avrundar.
                        newRates[currency.Code] = Math.Round(1m / perSek, 4);
                    }
                }
                //Kopierar över det nya kurserna
                foreach (var pair in newRates)
                {
                    RatesToSEK[pair.Key] = pair.Value;
                }
                //Sätter tiden så vi vet när vi behöver uppdatera igen.
                LastRateUpdate = DateTime.Now;
                //Ladda över et till fil också så att vi har det när vi startar pogrammet nästa gång.
                SaveRatesToFile();
                return true;
            }
            catch (Exception) { return false; }
        }
    }
}
