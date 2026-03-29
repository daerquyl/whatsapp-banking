namespace BankingChatbotWebAPI.Services;

public interface IConversationalEngine
{
    Task<(List<string> Messages, string? Variables)> ProcessUserInput(string sessionId, string text);
}
