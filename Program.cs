using Microsoft.Extensions.Configuration;
using fruitb0t.Authentication;

namespace fruitb0t
{
    public class Program
    {
        private static readonly IConfigurationRoot _config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddUserSecrets<Program>()
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();
        private static AuthTokenProvider _tokenProvider = new  AuthTokenProvider();
        
        public static async Task Main(string[] args)
        {
            Console.WriteLine($"client_id: {_config["client_id"]}");
            Console.WriteLine($"AuthUrl: {_config["AuthUrl"]}");

            var authToken = await _tokenProvider.GetAuthToken(_config["client_id"], _config["client_secret"]);
            Console.WriteLine($"Auth token response: {authToken}");
            
            Console.WriteLine("Press any key to exit fruitb0t");
            Console.ReadLine();
        }
    }
}