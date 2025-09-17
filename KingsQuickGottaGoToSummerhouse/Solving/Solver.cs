using KingsQuickGottaGoToSummerhouse.Client;
using KingsQuickGottaGoToSummerhouse.Dto;
using KingsQuickGottaGoToSummerhouse.Solving.Helpers;
using KingsQuickGottaGoToSummerhouse.Utils.Interface;

namespace KingsQuickGottaGoToSummerhouse.Solving
{
    public class Solver
    {
        private readonly FetchingClient _client;
        private readonly IUrlChecker _urlChecker;

        public Solver(FetchingClient client, IUrlChecker urlChecker)
        {
            _client = client;
            _urlChecker = urlChecker;
        }

        public async Task SolveAsync(string input)
        {
            if (!_urlChecker.IsValidUrl(input, out var uri) || uri == null)
            {
                Console.WriteLine($"Invalid URL: {input}");
                return;
            }

            Console.WriteLine($"Fetching data from: {uri}");

            var data = await _client.GetData(uri.ToString());
            if (data == null)
            {
                Console.WriteLine($"Fetch ussuccessful");
            }

            // no-multi-iterate on data handling
            var list = data!.ToList();

            Console.WriteLine($"Fetch successful");

            // multithread? - with list possible, out of scope
            HowMany(list);
            WhichLongest(list);
            WhichLongestHouse(list);
            WhichCommonName(list);
        }

        internal static void HowMany(IList<KingDto> list)
        {
            var cnt = list.Count;
            Console.WriteLine($"Q1: {cnt} DTO objects in collection");
        }

        internal static void WhichLongest(IList<KingDto> list)
        {
            var monarchDurations = list.Select(m =>
            {
                int duration = DurationHelpers.GetDuration(m.Years, DateTime.Now.Year);
                return (m, duration);
            }).ToList();

            var longest = monarchDurations.OrderByDescending(x => x.duration).First();

            Console.WriteLine($"Q2: Should be {longest.m.Name} with {longest.duration}");
        }

        internal static void WhichLongestHouse(IList<KingDto> list)
        {
            var longest = list
                        .Select(m => new { m.House, Duration = DurationHelpers.GetDuration(m.Years, DateTime.Now.Year) })
                        .GroupBy(x => x.House)
                        .Select(g => new { House = g.Key, Years = g.Sum(x => x.Duration) })
                        .OrderByDescending(x => x.Years)
                        .First();

            Console.WriteLine($"Q3: Should be {longest.House} with {longest.Years}");
        }

        internal static void WhichCommonName(IList<KingDto> list)
        {
            var commonName = list
                            .Select(m => m.Name.Split(' ')[0]) // expecting clean data
                            .GroupBy(fn => fn)
                            .Select(g => new { Name = g.Key, Count = g.Count() })
                            .OrderByDescending(x => x.Count)
                            .First();

            Console.WriteLine($"Q4: Should be {commonName.Name} with {commonName.Count}");
        }
    }
}
