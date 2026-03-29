
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceRequestTrackingHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_REQUEST_TRACKING;

        private readonly ICBSService _bankService;

        public ServiceRequestTrackingHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            var type = $"Nouvelle carte";
            var statut = $"En cours de traitement";
            return (InternalReturnMessage.SERVICE_TRACKING_RESPONSE, $"{{ \"1\": \"{type}\", \"2\": \"{statut}\" }}", InternalSessionState.THANKS);
        }
    }
}
