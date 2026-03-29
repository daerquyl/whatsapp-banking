using System;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers;
    
public class AccountRIBHandler : BaseStateBasedInternalComingMessageHandler
{
    private readonly ICBSService _bankService;

    public AccountRIBHandler(ICBSService bankService)
    {
        _bankService = bankService;
    }

    public override InternalSessionState State => InternalSessionState.ACCOUNT_INQUIRY_RIB;

    public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
    {
        if (text is null)
        {
            throw new WrongUserInputException(nameof(InternalSessionState.ACCOUNT_INQUIRY_RIB));
        }

        return await GetAccountRIB(sessionId, text);
    }

    private async Task<(string Message, string? Variables, InternalSessionState NextState)> GetAccountRIB(string sessionId, string accountType)
    {
        var rib = await _bankService.GetAccountRIB(sessionId, accountType);

        if (rib is null)
        {
            //throw new BankDataNotFoundException($"No rib details found for Account {account} and sessionId {sessionId}", null);
            return (InternalReturnMessage.ACCOUNT_NO_ACTIVE_ACCOUNT, ProcessTemplate(rib, accountType), InternalSessionState.ACCOUNT_INQUIRY_RIB);
        }

        return (InternalReturnMessage.ACCOUNT_RIB_DISPLAY, ProcessTemplate(rib, accountType), InternalSessionState.THANKS);
    }

    private string ProcessTemplate(AccountRIB? rib, string accountType)
    {
        var variables = $"{{ \"1\": \"{rib.Title}\", \"2\": \"{rib.RIB}\", \"3\": \"{rib.IBAN}\", \"4\": \"{rib.BIC}\", \"5\": \"{rib.Etat}\", \"6\": \"{accountType}\"  }}";
        return variables;
    }
}
