
using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class CardRequestDoneHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.CARD_REQUEST_DONE;

        private readonly ICBSService _bankService;

        public CardRequestDoneHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            if (text == "Oui")
            {
                var suivi = $"CD-{Guid.NewGuid().ToString().Substring(0, 10)}".ToUpper();
                return (InternalReturnMessage.CARD_REQUEST_DONE_THANKS, $"{{ \"1\": \"{suivi}\" }}", InternalSessionState.THANKS);
            }
            else
            {
                return (InternalReturnMessage.PRINCIPAL_MENU_THANKS, "{}", InternalSessionState.PRINCIPAL_MENU);
            }
        }
    }
}
