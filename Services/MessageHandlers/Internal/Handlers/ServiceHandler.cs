using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class ServiceHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_PRINCIPAL_MENU;

        public ServiceHandler(ICBSService bankService)
        {
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return text switch
            {
                "1" => (InternalReturnMessage.ACCOUNT_CHOICE, "{}", InternalSessionState.CARD_REQUEST),
                //"3" => (InternalReturnMessage.SERVICE_COUPE_FILE, "{}", InternalSessionState.PRINCIPAL_MENU),
                "4" => (InternalReturnMessage.RDV_URL, "{}", InternalSessionState.FORM_RETURN),
                "5" => (InternalReturnMessage.BRANCHES_URL, "{}", InternalSessionState.PRINCIPAL_MENU),

                _ => (InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.CLAIM_PRINCIPAL_MENU)
            };
        }
    }
}
