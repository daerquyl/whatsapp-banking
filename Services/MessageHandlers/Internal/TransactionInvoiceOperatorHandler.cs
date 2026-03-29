using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class TransactionInvoiceOperatorHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_INVOICE_OPERATOR;

        private readonly ICBSService _bankService;

        public TransactionInvoiceOperatorHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            var operatorsExists = _data.TryGetValue("invoiceoperators", out var operators);
            var currentOperator = (operators as List<TransactionInvoiceOperator>)
                ?.FirstOrDefault(b => b.Number == text);

            var validOperator = operatorsExists && currentOperator is not null;

            if(!validOperator)
            {
                return (InternalReturnMessage.TRANSACTION_INVOICE_OPERATORS_RETRY, 
                    "{}",  
                    InternalSessionState.TRANSACTION_INVOICE_OPERATOR
                );
            }
            
            _data.Remove("invoiceoperatorname");
            _data.Remove("invoiceoperatornumber");
            _data.Add("invoiceoperatorname", currentOperator.Name);
            _data.Add("invoiceoperatornumber", currentOperator.Number);

            return (InternalReturnMessage.TRANSACTION_ENTER_INVOICE_NUMBER, "{}", InternalSessionState.TRANSACTION_INVOICE_NUMBER);
        }
    }
}
