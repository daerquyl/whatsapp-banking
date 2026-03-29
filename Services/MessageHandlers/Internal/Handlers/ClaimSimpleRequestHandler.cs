
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class ClaimSimpleRequestHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.CLAIM_SIMPLE_REQUEST;

        private readonly ICBSService _bankService;

        public ClaimSimpleRequestHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            var suivi = $"R-{Guid.NewGuid().ToString().Substring(0, 10)}".ToUpper();
            return (InternalReturnMessage.CLAIM_REQUEST_DONE_THANKS, $"{{ \"1\": \"{suivi}\" }}", InternalSessionState.THANKS);
        }
    }
}
