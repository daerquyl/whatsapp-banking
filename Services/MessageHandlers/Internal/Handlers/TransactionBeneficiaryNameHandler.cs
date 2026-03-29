
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionBeneficiaryAccountHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_BENEFICIARY_NAME;

        private readonly ICBSService _bankService;

        public TransactionBeneficiaryAccountHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {   
            return (InternalReturnMessage.TRANSACTION_BENEFICIARY_ACCOUNT, "{}", InternalSessionState.TRANSACTION_BENEFICIARY_ACCOUNT);
        }
    }
}
