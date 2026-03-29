
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceSkipLineRequestHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_SKIP_LINE_REQUEST;

        private readonly ICBSService _bankService;

        public ServiceSkipLineRequestHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            var numero = $"A048";
            var hourLimit = "14H00";
            return (InternalReturnMessage.SERVICE_SKIP_LINE_ACCEPTED, $"{{ \"1\": \"{numero}\", \"2\": \"{hourLimit}\" }}", InternalSessionState.THANKS);
        }
    }
}
