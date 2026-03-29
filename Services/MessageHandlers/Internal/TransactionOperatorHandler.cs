using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class TransactionOperatorHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_OPERATOR;

        private readonly ICBSService _bankService;

        public TransactionOperatorHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

#region OPERATEURS
            var operatorsExists = _data.TryGetValue("operators", out var operators);
            var currentOperator = (operators as List<TransactionWalletOperator>)
                ?.FirstOrDefault(b => b.Number == text);

            var validOperator = operatorsExists && currentOperator is not null;

            if(!validOperator)
            {
                return (InternalReturnMessage.TRANSACTION_OPERATORS_RETRY, 
                    "{}",  
                    InternalSessionState.TRANSACTION_OPERATOR
                );
            }
            
            _data.Remove("operatorname");
            _data.Remove("operatornumber");
            _data.Add("operatorname", currentOperator.Name);
            _data.Add("operatornumber", currentOperator.Number);
#endregion

#region BENEFICIAIRES
            var beneficiaries = await _bankService.GetTransactionBeneficiaries(sessionId, TransactionType.WALLET);

            if(beneficiaries is null || !beneficiaries.Any())
            {
                return (InternalReturnMessage.TRANSACTION_NO_BENEFICIARY, "{}", InternalSessionState.THANKS);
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
#endregion
        }
    }
}
