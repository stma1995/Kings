using KingsQuickGottaGoToSummerhouse.Client;
using KingsQuickGottaGoToSummerhouse.Solving;
using KingsQuickGottaGoToSummerhouse.Utils;
using KingsQuickGottaGoToSummerhouse.Utils.Interface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace KingsQuickGottaGoToSummerhouse
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // TODO: DISCLAIMER: expecting clean data in 30 minutes task
            // TODO: and url as arg. - minor checks built in

            var client = new FetchingClient();

            // DI, would have a reuseable fetchingclient, ASP.NET would be suitable
            using IHost host = Host.CreateDefaultBuilder(args)
                .ConfigureServices((_, services) =>
                {
                    // Register HttpClient as singleton
                    services.AddSingleton<FetchingClient>(client);

                    // Register UrlChecker as a singleton service
                    services.AddSingleton<IUrlChecker, UrlChecker>();

                    services.AddSingleton<Solver>();
                })
                .Build();

            var solver = host.Services.GetRequiredService<Solver>();

            await solver.SolveAsync(args[0]);

            Console.WriteLine("DONE!");
        }
    }
}