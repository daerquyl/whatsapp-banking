using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class ClaimHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.CLAIM_PRINCIPAL_MENU;

        public ClaimHandler(ICBSService bankService)
        {
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return text switch
            {
                "1" => (InternalReturnMessage.CLAIM_ENTER_DETAILS, "{}", InternalSessionState.CLAIM_SIMPLE_REQUEST),
                "2" => (InternalReturnMessage.CLAIM_SERVICE_URL, $"{{ \"1\": \"Cliquez pour saisir une réclamation complète.\", \"2\": \"\" }}", InternalSessionState.FORM_RETURN),
                "3" => (InternalReturnMessage.CLAIM_TRACK_REQUEST, $"{{ \"1\": \"Accéder au service de suivi des réclamations.\", \"2\": \"track\" }}", InternalSessionState.FORM_RETURN),
                "4" => (InternalReturnMessage.T_PRINCIPAL_MENU_LIGHT, "{}", InternalSessionState.PRINCIPAL_MENU),

                _ => (InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.CLAIM_PRINCIPAL_MENU)
            };
        }
    }
}
