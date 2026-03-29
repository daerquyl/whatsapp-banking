using System.Collections.Concurrent;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal;

public class InternalIncomingMessageHandlerException : Exception
{
    public List<string> Messages { get; set; }
    public InternalSessionState NextState { get; set; }

    public InternalIncomingMessageHandlerException(List<string> messages, InternalSessionState nextState): base()
    {
        this.Messages = messages;
        this.NextState = nextState;
    }
}

public class InternalIncomingMessageHandler : IIncomingMessageHandler
{
    private readonly ConcurrentDictionary<string, (InternalSessionState State, DateTime LastActivity)> _sessionStates = new();
    private readonly ConcurrentDictionary<string, Dictionary<object, object>> _sessionData = new();

    private static readonly InternalSessionState[] TerminationStates = new[] {
        InternalSessionState.THANKS,
        InternalSessionState.GREETING,
        InternalSessionState.PRINCIPAL_MENU,
    };

    private readonly IReadOnlyCollection<IStateBasedInternalComingMessageHandler> _incomingMessagesHandlers;
    private readonly ICBSService _bankService;
    private static readonly TimeSpan SessionTimeout = TimeSpan.FromSeconds(180);

    public InternalIncomingMessageHandler(IEnumerable<IStateBasedInternalComingMessageHandler> incomingMessagesHandlers, ICBSService bankService)
    {
        _incomingMessagesHandlers = incomingMessagesHandlers?.ToList() ?? throw new ArgumentNullException(nameof(incomingMessagesHandlers));
        _bankService = bankService;
    }

    public async Task<(List<string> Messages, string? Variables)> HandleMessage(string sessionId, string text)
    {
        var sessionDict = _sessionData.GetOrAdd(sessionId, _ => new Dictionary<object, object>());

        try
        {
            ValidateInputs(sessionId, text);
            InitializeSessionState(sessionId);

 
            await GetOrFetchFromSession(sessionDict, "cgu", async () =>
            {
                var result = await _bankService.GetCGU(sessionId);
                sessionDict["cgu"] = result;
                return result;
            });

            await GetOrFetchFromSession(sessionDict, "subscription", async () =>
            {
                var result = await _bankService.GetSubscription(sessionId);
                sessionDict["subscription"] = result;
                return result;
            });

            if (HandleFailuresAndReturnToMenu(sessionId, text))
            {
                var subscriptionName = (sessionDict["subscription"] as Subscription)?.Name ?? "";
                sessionDict.Clear();
                return (new List<string> {string.IsNullOrEmpty(subscriptionName) ? InternalReturnMessage.T_PRINCIPAL_MENU : InternalReturnMessage.T_PRINCIPAL_MENU_NAMED },
                    $"{{ \"1\": \"{subscriptionName}\" }}");
            }

            var currentState = _sessionStates[sessionId].State;
            var handler = GetHandlerForState(currentState)
                ?? throw new InvalidOperationException($"No handler found for state: {currentState}");

            handler.SetData(sessionDict);

            var response = await handler.Handle(sessionId, text);

            //if (TerminationStates.Contains(response.NextState))
                //sessionDict.Clear();

            var messages = new List<string> { response.Message };

            if (response.Message == InternalReturnMessage.T_CGU_MENU)
            {
                messages.Add(InternalReturnMessage.T_CGU_MENU_BUTTON);
                response.Variables = $"{{ \"1\": \"{sessionId}\" }}";
            }

            if (response.NextState == InternalSessionState.THANKS)
            {
                var subscription = sessionDict["subscription"] as Subscription;
                messages.Add(subscription == null
                    ? InternalReturnMessage.T_THANKS_MENU_VISITOR
                    : InternalReturnMessage.T_THANKS_MENU);

                response.NextState = InternalSessionState.PRINCIPAL_MENU;
            }

            UpdateSessionState(sessionId, response.NextState);
            return (messages, response.Variables);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            var subscription = sessionDict["subscription"] as Subscription;
            //_sessionData[sessionId]?.Clear();

            throw new InternalIncomingMessageHandlerException(new List<string> () {
            subscription == null
                    ? InternalReturnMessage.T_THANKS_MENU_VISITOR
                    : InternalReturnMessage.T_THANKS_MENU},
            InternalSessionState.PRINCIPAL_MENU);
        }
    }

    private void ValidateInputs(string sessionId, string text)
    {
        if (string.IsNullOrEmpty(sessionId))
            throw new ArgumentException("Session ID cannot be null or empty.", nameof(sessionId));

        if (string.IsNullOrEmpty(text))
            throw new ArgumentException("Text cannot be null or empty.", nameof(text));
    }

    private void InitializeSessionState(string sessionId)
    {
        _sessionStates.AddOrUpdate(sessionId,
            _ => (InternalSessionState.GREETING, DateTime.UtcNow),
            (_, existing) => existing);
    }

    private IStateBasedInternalComingMessageHandler? GetHandlerForState(InternalSessionState state)
    {
        return _incomingMessagesHandlers.FirstOrDefault(h => h.State == state);
    }

    private bool HandleFailuresAndReturnToMenu(string sessionId, string text)
    {
        if (text.ToUpper().Contains("ACCUEIL"))
        {
            _sessionStates[sessionId] = (InternalSessionState.PRINCIPAL_MENU, DateTime.UtcNow);
            return true;
        }
        return false;
    }

    private void UpdateSessionState(string sessionId, InternalSessionState nextState)
    {
        _sessionStates[sessionId] = (nextState, DateTime.UtcNow);
    }

    public void CleanUpSessions()
    {
        var now = DateTime.UtcNow;
        var expiredSessions = _sessionStates
            .Where(kv => now - kv.Value.LastActivity > SessionTimeout)
            .Select(kv => kv.Key)
            .ToList();

        foreach (var sessionId in expiredSessions)
        {
            _sessionStates.Remove(sessionId, out _);
        }

        Console.WriteLine($"Sessions cleaned: {expiredSessions.Count} sessions removed.");
    }

    private async Task<T?> GetOrFetchFromSession<T>(Dictionary<object, object> sessionDict, object key, Func<Task<T>> fetchFunc) where T : class
    {
        if (sessionDict.TryGetValue(key, out var obj) && obj is T typedObj)
        {
            return typedObj;
        }

        var fetched = await fetchFunc();
        sessionDict[key] = fetched; // store result, even if null
        return fetched;
    }
}