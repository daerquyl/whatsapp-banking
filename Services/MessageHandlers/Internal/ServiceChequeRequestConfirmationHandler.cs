
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceChequeRequestConfirmationHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_INQUIRY_CHEQUE_REQUEST_CONFIRMATION;

        private readonly ICBSService _bankService;

        public ServiceChequeRequestConfirmationHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            return (InternalReturnMessage.SERVICE_CHEQUE_REQUEST_CONFIRMATION, $"{{ \"1\": \"{text}\" }}", InternalSessionState.SERVICE_INQUIRY_CHEQUE_REQUEST);
        }
    }
}
