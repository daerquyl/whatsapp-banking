
using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class CardRequestConfirmationHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.CARD_REQUEST_CONFIRMATION;

        private readonly ICBSService _bankService;

        public CardRequestConfirmationHandler(ICBSService bankService)
        {
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            return (InternalReturnMessage.CARD_REQUEST_CONFIRMATION, $"{{ \"1\": \"{text}\" }}", InternalSessionState.CARD_REQUEST_DONE);
        }
    }
}
