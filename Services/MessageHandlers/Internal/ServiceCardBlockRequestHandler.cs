
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceCardBlockRequestHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_CARD_BLOCK_REQUEST;

        private readonly ICBSService _bankService;

        public ServiceCardBlockRequestHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            if(text == "Oui")
            {
                return (InternalReturnMessage.SERVICE_CARD_BLOCK_ACCEPTED, "{}", InternalSessionState.THANKS);
            }else
            {
                return (InternalReturnMessage.PRINCIPAL_MENU_THANKS, "{}", InternalSessionState.PRINCIPAL_MENU);
            }
        }
    }
}
