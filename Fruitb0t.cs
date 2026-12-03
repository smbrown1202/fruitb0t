using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using fruitb0t.Authentication;

namespace fruitb0t;

public sealed class Fruitb0t(
    IConfiguration configuration, 
    IAuthTokenProvider tokenProvider,
    IChatHandler chatHandler) : BackgroundService
{
    private readonly IConfiguration _configuration = configuration;

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        var clientId = _configuration["client_id"];
        var clientSecret = _configuration["client_secret"];

        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            throw new InvalidOperationException("Client ID or Secret is not configured.");
        }

        try
        {
            var token = await tokenProvider.GetAuthToken(clientId, clientSecret);
            Console.WriteLine("Bot authenticated successfully.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        catch (Exception exception)
        {
            Console.WriteLine($"{exception}: Bot failed to start.");
            throw;
        }

        // Replace this loop with Twitch connection/event handling.
        while (!cancellationToken.IsCancellationRequested)
        {
            Console.WriteLine($"Worker running at: {DateTimeOffset.Now}");
            await Task.Delay(5000, cancellationToken);
        }
    }
}