namespace fruitb0t;

public interface IChatHandler
{
    public Task HandleMessage();
    public Task SendMessage(string message);
}