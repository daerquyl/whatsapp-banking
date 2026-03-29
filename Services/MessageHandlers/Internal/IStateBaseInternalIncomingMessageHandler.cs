namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal;


public interface IStateBasedInternalComingMessageHandler
{
    InternalSessionState State { get; }

    void SetData(IDictionary<object, object> data);

    Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text);
}
