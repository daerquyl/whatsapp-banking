
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionNoBeneficiaryHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_NO_BENEFICIARY;

        private readonly ICBSService _bankService;

        public TransactionNoBeneficiaryHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return text switch
            {
                "1" => (InternalReturnMessage.TRANSACTION_BENEFICIARY_NAME, "{}", InternalSessionState.TRANSACTION_BENEFICIARY_NAME),
                "2" => (InternalReturnMessage.TRANSACTION_MENU, "{}", InternalSessionState.TRANSACTION_PRINCIPAL_MENU),

                _ => (InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.TRANSACTION_PRINCIPAL_MENU)
            }; 
        }
    }
}
