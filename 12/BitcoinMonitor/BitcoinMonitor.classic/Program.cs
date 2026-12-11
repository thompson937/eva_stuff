using BitcoinMonitor.Model;

namespace BitcoinMonitor.classic
{
    // dofactory.com
    internal class Program
    {
        static decimal? _latestRate;
        static decimal? _latestMax;

        static void Main(string[] args)
        {
            System.Timers.Timer timer = new System.Timers.Timer(5000);
            timer.Elapsed += OnCheckRate;
            timer.Start();

            Console.WriteLine("Fetching real-time BTC-EUR exchange. Press any key to exit\n");
            Console.ReadKey();
        }

        private static async void OnCheckRate(object? sender, System.Timers.ElapsedEventArgs e)
        {
            decimal? rate = await BitcoinRateFetcher.Fetch();
            if (!rate.HasValue) return;
            
            int rateInt = Convert.ToInt32(rate);

            if (!_latestRate.HasValue)
            {
                Console.WriteLine($"BTC: {rateInt} EUR");
            }
            else
            {
                int latestRateInt = Convert.ToInt32(_latestRate);
                if (rateInt != latestRateInt) Console.WriteLine($"BTC: {rateInt} EUR");

                _latestRate = rate;

                if (!_latestMax.HasValue || _latestMax < rate)
                {
                    _latestMax = rate;
                    Console.WriteLine($"NEW MAX: {rate:0.##} EUR");
                }
            }
        }
    }
}
