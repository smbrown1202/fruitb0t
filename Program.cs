using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;

namespace fruitb0t
{
    public class Program
    {
        private static readonly IConfigurationRoot _config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddUserSecrets<Program>()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();
        
        public static async Task Main(string[] args)
        {
            Console.WriteLine($"client_id: {_config["client_id"]}");
            Console.WriteLine($"AuthUrl: {_config["AuthUrl"]}");

            var authToken = await GetAuthToken();
            Console.WriteLine($"Auth token response: {authToken}");
        }

        private static async Task<string> GetAuthToken()
        {
            var stringResponse = string.Empty;
            using var client = new HttpClient();
            var content = new Dictionary<string, string>
            {
                { "client_id", _config["client_id"] },
                { "client_secret", _config["client_secret"] },
                { "grant_type", "client_credentials"}
            };

            try
            {
                var response = await client.PostAsync(_config["AuthUrl"], new FormUrlEncodedContent(content));
                response.EnsureSuccessStatusCode();
                stringResponse = await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

            return stringResponse;
        }
    }
}