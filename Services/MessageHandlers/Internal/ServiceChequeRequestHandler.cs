
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceChequeRequestHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_INQUIRY_CHEQUE_REQUEST;

        private readonly ICBSService _bankService;

        public ServiceChequeRequestHandler(ICBSService bankService)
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
                var suivi = $"CH-{Guid.NewGuid().ToString().Substring(0, 10)}".ToUpper();
                return (InternalReturnMessage.SERVICE_REQUEST_DONE_THANKS, $"{{ \"1\": \"{suivi}\" }}", InternalSessionState.THANKS);
            }else
            {
                return (InternalReturnMessage.PRINCIPAL_MENU_THANKS, "{}", InternalSessionState.PRINCIPAL_MENU);
            }
        }
    }
}
