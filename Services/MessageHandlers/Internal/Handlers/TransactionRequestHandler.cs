
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionRequestHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_REQUEST;

        private readonly ICBSService _bankService;

        public TransactionRequestHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            if(text != "password")
            {
                return (InternalReturnMessage.TRANSACTION_REQUEST_NOT_AUTHORIZED, "{}", InternalSessionState.THANKS);
            }

            var suivi = $"TR-{Guid.NewGuid().ToString().Substring(0, 10)}".ToUpper();
            return (InternalReturnMessage.TRANSACTION_REQUEST_DONE_THANKS, $"{{ \"1\": \"{suivi}\" }}", InternalSessionState.THANKS);
        }
    }
}
