namespace fruitb0t.Authentication;

public interface IAuthTokenProvider
{ 
    public Task<string> GetAuthToken(string clientId, string clientSecret);
}