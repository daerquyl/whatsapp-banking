
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionReasonHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_REASON;

        private readonly ICBSService _bankService;
        private readonly string _currency;


        public TransactionReasonHandler(ICBSService bankService)
        {
            _bankService = bankService;
            _currency = "FCFA";
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            _data.Remove("reason");
            _data.Add("reason", text);

            //Wallet
            if(_data["type"].Equals(TransactionType.WALLET))
            {
                return (InternalReturnMessage.TRANSACTION_WALLET_CONFIRMATION, 
                    $"{{ \"1\": \"{_data["typedesc"]}\", \"2\": \"{MoneyFormatter.Format(_data["amount"]?.ToString())} {_currency}\", \"3\": \"{_data["beneficiaryname"]}\", \"4\": \"{_data["reason"]}\", \"5\": \"{_data["operatorname"]}\" }}", 
                    InternalSessionState.TRANSACTION_CONFIRMATION
                );
            }
        
            //Wire Transfert
            return (InternalReturnMessage.TRANSACTION_CONFIRMATION, 
                $"{{ \"1\": \"{_data["typedesc"]}\", \"2\": \"{MoneyFormatter.Format(_data["amount"]?.ToString())} {_currency}\", \"3\": \"{_data["beneficiaryname"]}\", \"4\": \"{_data["reason"]}\" }}", 
                InternalSessionState.TRANSACTION_CONFIRMATION
            );
        }
    }
}
