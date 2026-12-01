using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using fruitb0t.Authentication;

namespace fruitb0t;

public sealed class Fruitb0t(IConfiguration configuration, IAuthTokenProvider tokenProvider, ILogger logger) : BackgroundService
{
    private readonly IAuthTokenProvider _tokenProvider = tokenProvider;
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger _logger = logger;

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
            var token = await _tokenProvider.GetAuthToken(
                clientId,
                clientSecret);

            _logger.LogInformation("Bot authenticated successfully.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Normal application shutdown.
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Bot failed to start.");
            throw;
        }

        // Replace this loop with Twitch connection/event handling.
        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
        }
    }
}
