
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class TransactionInvoiceNumberHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_INVOICE_NUMBER;

        private readonly ICBSService _bankService;

        private readonly string _currency;

        public TransactionInvoiceNumberHandler(ICBSService bankService)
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

            var amount = new Random().Next() > 0.5 ? 12450 : 0;
            if(amount == 0)
            {
                return (InternalReturnMessage.TRANSACTION_ENTER_INVOICE_NUMBER_RETRY, 
                    "{}", 
                    InternalSessionState.TRANSACTION_INVOICE_NUMBER
                );
            }
            _data.Remove("invoicenumber");
            _data.Add("invoicenumber", text);

            return (InternalReturnMessage.TRANSACTION_INVOICE_CONFIRMATION, 
                $"{{ \"1\": \"{_data["typedesc"]}\", \"2\": \"{MoneyFormatter.Format(amount)} {_currency}\", \"3\": \"{_data["invoicenumber"]}\", \"4\": \"{_data["invoiceoperatorname"]}\" }}", 
                InternalSessionState.TRANSACTION_CONFIRMATION
            );
        }
    }
}
