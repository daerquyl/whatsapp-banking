namespace BankingChatbotWebAPI.Services.MessageHandlers;

public class ConversationalEngine: IConversationalEngine
{
    private IIncomingMessageHandler _baseIncomingMessageHandler;
    
    public ConversationalEngine(IIncomingMessageHandler baseIncomingMessageHandler)
    {
        _baseIncomingMessageHandler = baseIncomingMessageHandler;
    }

    public async Task<(List<string> Messages, string? Variables)> ProcessUserInput(string sessionId, string text)
    {
        return await _baseIncomingMessageHandler.HandleMessage(sessionId, text);
    }

    // public void ReturnToPrincipalMenu(string sessionId)
    // {
    //     _baseIncomingMessageHandler.ResetSession(sessionId);
    // }
}
