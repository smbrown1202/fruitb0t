using fruitb0t.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace fruitb0t;
public class Program
{
    public static async Task Main(string[] args)
    {
        //create ApplicationBuilder obj to manage config/services/runtime
        var builder = Host.CreateApplicationBuilder();

        // TODO: implement IHttpClientFactory
        
        builder.Configuration
        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
        .AddUserSecrets<Program>();

        builder.Services
            .AddSingleton<IAuthTokenProvider, AuthTokenProvider>()
            .AddSingleton<IChatHandler, ChatHandler>()
            .AddHostedService<Fruitb0t>();

        var host = builder.Build();
        await host.RunAsync();
    }
}