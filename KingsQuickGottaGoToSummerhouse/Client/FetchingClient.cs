using KingsQuickGottaGoToSummerhouse.Dto;
using System.Text.Json;

namespace KingsQuickGottaGoToSummerhouse.Client
{
    public class FetchingClient
    {
        private readonly HttpClient _httpClient;

        public FetchingClient()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IEnumerable<KingDto>?> GetData(string url)
        {
            try
            {
                string json = await _httpClient.GetStringAsync(url);
                var data = JsonSerializer.Deserialize<IEnumerable<KingDto>>(json);

                return data;
            }
            catch (Exception e)
            {
                Console.WriteLine("Data not available or malformed" + e.StackTrace);
                return null;
            }
        }
    }
}
