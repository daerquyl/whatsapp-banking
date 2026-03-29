
using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class CardRequestHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.CARD_REQUEST;

        private readonly ICBSService _bankService;

        public CardRequestHandler(ICBSService bankService)
        {
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            return (InternalReturnMessage.CARD_REQUEST_CHOICES, "{}", InternalSessionState.CARD_REQUEST_CONFIRMATION);
        }
    }
}
