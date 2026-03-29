using System;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;
using static Google.Rpc.Help.Types;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers;

public class AccountHistoryHandler : BaseStateBasedInternalComingMessageHandler
{
    private readonly ICBSService _bankService;

    public AccountHistoryHandler(ICBSService bankService)
    {
        _bankService = bankService;
    }

    public override InternalSessionState State => InternalSessionState.ACCOUNT_INQUIRY_HISTORY;

    public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
    {
        if (text is null)
        {
            //throw new WrongUserInputException(nameof(InternalSessionState.ACCOUNT_INQUIRY_HISTORY_CHOOSE_ACCOUNT_MENU));
        }

        return await GetAccountHistory(sessionId, text);
    }

    private async Task<(string Message, string? Variables, InternalSessionState NextState)> GetAccountHistory(string sessionId, string accountType)
    {
        var history = await _bankService.GetAccountHistory(sessionId, accountType);

        if (history is null)
        {
            //throw new BankDataNotFoundException($"No history details found for Account {account} and sessionId {sessionId}", null);
            return (InternalReturnMessage.ACCOUNT_NO_ACTIVE, ProcessTemplate(history, accountType), InternalSessionState.ACCOUNT_INQUIRY_HISTORY);
        }

        return (InternalReturnMessage.ACCOUNT_HISTORY_DISPLAY, ProcessTemplate(history, accountType), InternalSessionState.THANKS);
    }

    private string ProcessTemplate(IEnumerable<AccountHistoryLine>? history, string accountType)
    {
        var historyStringList = history?.Take(5).Select(line =>
        InternalReturnMessage.ACCOUNT_HISTORY_LINE
            .Replace($"@{nameof(line.Amount)}", $"*{MoneyFormatter.Format(line.Amount)}*")
            .Replace($"@{nameof(line.Currency)}", $"*{line.Currency}*")
            .Replace($"@{nameof(line.Date)}", line.Date)
            .Replace($"@{nameof(line.Description)}", line.Description)
            .Replace($"@{nameof(line.Type)}", line.Type))
        .ToList();

        // Format the history string for JSON compatibility and Twilio variable usage
        var formattedHistory = string.Join("\\n\\n-", historyStringList.Select(item => item.Replace("\"", "\\\"").Replace("'", " ")));

        // Construct the JSON object for Twilio
        var variables = $"{{ \"1\": \"-{formattedHistory}\", \"2\": \"0123493900\" }}";

        return variables;
    }
}
