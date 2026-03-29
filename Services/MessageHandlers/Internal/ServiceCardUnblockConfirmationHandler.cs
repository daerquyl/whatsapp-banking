
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceCardUnblockConfirmationHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_CARD_UNBLOCK_CONFIRMATION;

        private readonly ICBSService _bankService;

        public ServiceCardUnblockConfirmationHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            var card = $"634828XXXX3456";
            var type = "MASTER CARD VIP";

            return (InternalReturnMessage.SERVICE_CARD_UNBLOCK_CONFIRMATION, 
                $"{{ \"1\": \"{type}\", \"2\": \"{card}\" }}",
                InternalSessionState.SERVICE_CARD_BLOCK_REQUEST);
        }
    }
}
