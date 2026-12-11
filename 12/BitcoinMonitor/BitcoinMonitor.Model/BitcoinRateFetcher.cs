using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace BitcoinMonitor.Model
{
    public class BitcoinRateFetcher
    {
        private const string apiUrl = "https://api.binance.com/api/v3/ticker/price?symbol=BTCEUR";

        public static async Task<decimal?> Fetch()
        {
            try
            {
                using var client = new HttpClient();
                var response = await client.GetFromJsonAsync<BitcoinResponse>(apiUrl);
                return response?.price;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fetch error: " + ex.Message);
                return null;
            }
        }
    }
}
