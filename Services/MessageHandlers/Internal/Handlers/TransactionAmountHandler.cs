
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionAmountHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_AMOUNT;

        private readonly ICBSService _bankService;
        private readonly decimal _maxAmount;
        private readonly string _currency;


        public TransactionAmountHandler(ICBSService bankService)
        {
            _bankService = bankService;
            _maxAmount = 100000;
            _currency = "FCFA";
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            if(decimal.TryParse(text, out var amount) && amount > _maxAmount)
            {
                return (InternalReturnMessage.TRANSACTION_ENTER_AMOUNT, 
                    $"{{ \"1\": \"{_data["typedesc"]}\", \"2\": \"{MoneyFormatter.Format(_maxAmount)} {_currency}\" }}", 
                    InternalSessionState.TRANSACTION_AMOUNT
                );
            }else 
            {
                _data.Remove("amount");
                _data.Add("amount", amount);
                return (InternalReturnMessage.TRANSACTION_ENTER_REASON, 
                    "{}", 
                    InternalSessionState.TRANSACTION_REASON
                );
            }
        }
    }
}