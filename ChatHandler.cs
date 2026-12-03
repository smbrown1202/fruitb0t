namespace fruitb0t;

public class ChatHandler : IChatHandler
{
    public Task HandleMessage()
    {
        throw new NotImplementedException();
        //connect to EventSub for new chat message
        //monitor continuously for new messages? 
    }

    public Task SendMessage(string message)
    {
        throw new NotImplementedException();
    }
}