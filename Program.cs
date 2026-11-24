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
        
        public static void Main(string[] args)
        {
            Console.WriteLine($"client_id: {_config["client_id"]}");
            Console.WriteLine($"AuthUrl: {_config["AuthUrl"]}");

            var authToken = GetAuthToken();
        }

        private static async Task<string> GetAuthToken()
        {
            using var client = new HttpClient();
            var content = new FormUrlEncodedContent([
                new KeyValuePair<string, string>("client_id", _config["client_id"]),
                new KeyValuePair<string, string>("client_secret", _config["client_secret"]),
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            ]);
            
            var response = await client.PostAsync(_config["AuthUrl"], content);
            response.EnsureSuccessStatusCode();
            var stringResponse = await response.Content.ReadAsStringAsync();
            return stringResponse;
        }
    }
}