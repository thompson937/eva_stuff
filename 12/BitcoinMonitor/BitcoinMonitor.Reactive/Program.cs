using System.Reactive.Linq;
using BitcoinMonitor.Model;

namespace BitcoinMonitor.Reactive
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var bitcoinObservable = Observable.Interval(TimeSpan.FromSeconds(2))
                .SelectMany(async _ => await BitcoinRateFetcher.Fetch())
                .Where(rate => rate.HasValue)
                .Select(rate => rate!.Value)
                .Publish().RefCount();

            var subscription = bitcoinObservable.Select(rate => Convert.ToInt32(rate))
                .DistinctUntilChanged()
                .Subscribe
                (
                    rate => Console.WriteLine($"BTC: {rate} EUR"),
                    ex => Console.WriteLine("Error: " + ex.Message),
                    () => Console.WriteLine("Monitor complete")
                );

            var maxSubscription = bitcoinObservable.Scan((max, current) => Math.Max(max, current))
                .DistinctUntilChanged()
                .Subscribe
                (
                    max => Console.WriteLine($"NEW MAX: {max:0.##}")
                );

            Console.ReadKey();
        }
    }
}
