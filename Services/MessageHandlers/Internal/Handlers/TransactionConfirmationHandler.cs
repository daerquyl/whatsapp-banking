
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionConfirmationHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_CONFIRMATION;

        private readonly ICBSService _bankService;

        public TransactionConfirmationHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            if(text == "Confirmer")
            {
                return (InternalReturnMessage.TRANSACTION_PASSWORD, "{}", InternalSessionState.TRANSACTION_REQUEST);
            }else
            {
                return (InternalReturnMessage.T_THANKS_MENU, "{}", InternalSessionState.PRINCIPAL_MENU);
            }
        }
    }
}
