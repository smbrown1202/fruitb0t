namespace fruitb0t.Authentication;

public class AuthTokenProvider : IAuthTokenProvider
{
    private readonly string _authUrl = "https://id.twitch.tv/oauth2/token";
    
    public async Task<string> GetAuthToken(string client_id, string client_secret)
    {
        var stringResponse = string.Empty;
        using var client = new HttpClient();
        var content = new Dictionary<string, string>
        {
            { "client_id", client_id },
            { "client_secret", client_secret },
            { "grant_type", "client_credentials"}
        };

        try
        {
            var response = await client.PostAsync(_authUrl, new FormUrlEncodedContent(content));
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