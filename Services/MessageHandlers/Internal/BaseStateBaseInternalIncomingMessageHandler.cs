
namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal;


public abstract class BaseStateBasedInternalComingMessageHandler : IStateBasedInternalComingMessageHandler
{
    public abstract InternalSessionState State { get; }
    protected IDictionary<object, object> _data { get; set; }

    public abstract Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text);

    public void SetData(IDictionary<object, object> data){
        this._data = data;
    }
}
