using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class TransactionHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_PRINCIPAL_MENU;

        private readonly ICBSService _bankService;

        public TransactionHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return text switch
            {
                "1" => await HandleWireTransfert(sessionId),
                "2" => await HandleBank2Wallet(sessionId),
                "3" => await HandleInvoicePaiement(sessionId),
                "10" => (string.IsNullOrEmpty(_data["subscriptionname"]?.ToString()) ? InternalReturnMessage.T_PRINCIPAL_MENU : InternalReturnMessage.T_PRINCIPAL_MENU_NAMED, $"{{ \"1\": \"{_data["subscriptionname"]}\" }}", InternalSessionState.PRINCIPAL_MENU),
                //"4" => (InternalReturnMessage.T_PRINCIPAL_MENU, $"{{ \"1\": \"{_data["subscriptionname"]}\" }}", InternalSessionState.PRINCIPAL_MENU),
                
                _ => (InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.TRANSACTION_PRINCIPAL_MENU)
            };
        }

        private async Task<(string Message, string? Variables, InternalSessionState NextState)> HandleWireTransfert(string sessionId)
        {
            _data.Remove("type");
            _data.Remove("typedesc");
            _data.Add("type", TransactionType.WIRE_TRANSFERT);
            _data.Add("typedesc", "virement");

            var beneficiaries = await _bankService.GetTransactionBeneficiaries(sessionId, TransactionType.WIRE_TRANSFERT);

            if(beneficiaries is null || !beneficiaries.Any())
            {
                return (InternalReturnMessage.TRANSACTION_NO_BENEFICIARY, "{}", InternalSessionState.TRANSACTION_NO_BENEFICIARY);
            }else {
                _data.TryAdd("beneficiaries", beneficiaries);
                 
                var beneficiariesStringList = beneficiaries?.Select(line =>
                InternalReturnMessage.TRANSACTION_BENEFICIARY_TEMPLATE
                    .Replace($"@{nameof(line.Number)}", $" *{line.Number}* ")
                    .Replace($"@{nameof(line.Name)}", $"*{line.Name}*"))
                .ToList();

                var formattedBeneficiaries = string.Join("\\n\\n-", beneficiariesStringList.Select(item => item.Replace("\"", "\\\"").Replace("'", " ")));
                _data.TryAdd("formatedbeneficiaries", formattedBeneficiaries);
                
                return (InternalReturnMessage.TRANSACTION_BENEFICIARIES, $"{{ \"1\": \"-{formattedBeneficiaries}\\n\\n\" }}", InternalSessionState.TRANSACTION_BENEFICIARY);
            }
        }  

        private async Task<(string Message, string? Variables, InternalSessionState NextState)> HandleBank2Wallet(string sessionId)
        {
            _data.Remove("type");
            _data.Remove("typedesc");
            _data.Add("type", TransactionType.WALLET);
            _data.Add("typedesc", "transfert mobile");

            var operators = await _bankService.GetTransactionWalletOperators();

            if(operators is null || !operators.Any())
            {
                return (InternalReturnMessage.TRANSACTION_NO_OPERATOR, "{}", InternalSessionState.THANKS);
            }else {
                _data.TryAdd("operators", operators);
                
                return (InternalReturnMessage.TRANSACTION_OPERATORS, "{}", InternalSessionState.TRANSACTION_OPERATOR);
            }
        }      

        private async Task<(string Message, string? Variables, InternalSessionState NextState)> HandleInvoicePaiement(string sessionId)
        {
            _data.Remove("type");
            _data.Remove("typedesc");
            _data.Add("type", TransactionType.INVOICE_PAYMENT);
            _data.Add("typedesc", "paiement");

            var operators = await _bankService.GetTransactionInvoiceOperators();

            if(operators is null || !operators.Any())
            {
                return (InternalReturnMessage.TRANSACTION_NO_INVOICE_OPERATOR, "{}", InternalSessionState.THANKS);
            }else {
                _data.TryAdd("invoiceoperators", operators);
                
                return (InternalReturnMessage.TRANSACTION_INVOICE_OPERATORS, "{}", InternalSessionState.TRANSACTION_INVOICE_OPERATOR);
            }
        }
    }
}
