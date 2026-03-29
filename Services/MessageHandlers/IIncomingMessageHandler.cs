namespace BankingChatbotWebAPI.Services.MessageHandlers;

public interface IIncomingMessageHandler
{
    Task<(List<string> Messages, string? Variables)> HandleMessage(string sessionId, string text);
    void CleanUpSessions();
}
