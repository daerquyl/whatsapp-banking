using System;
using System.Security.Principal;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class TransactionBeneficiaryHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.TRANSACTION_BENEFICIARY;

        private readonly ICBSService _bankService;

        private readonly decimal _maxAmount;
        private readonly string _currency;

        public TransactionBeneficiaryHandler(ICBSService bankService)
        {
            _bankService = bankService;
            _currency = "FCFA";
            _maxAmount = 100000;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }

            var beneficiariesExists = _data.TryGetValue("beneficiaries", out var beneficiaries);
            var currentBeneficiary = (beneficiaries as List<TransactionBeneficiary>)
                ?.FirstOrDefault(b => b.Number == text);

            var validBeneficiary = beneficiariesExists && currentBeneficiary is not null;

            /*if(!validBeneficiary)
            {
                var formatedBeneficiaries = _data["formatedbeneficiaries"];
                return (InternalReturnMessage.TRANSACTION_BENEFICIARIES_RETRY, 
                    $"{{ \"1\": \"\\n{formatedBeneficiaries}\" }}",  
                    InternalSessionState.TRANSACTION_BENEFICIARY
                );
            }*/
            
            _data.Remove("beneficiaryname");
            _data.Remove("beneficiarynumber");
            _data.Add("beneficiaryname", currentBeneficiary.Name);
            _data.Add("beneficiarynumber", currentBeneficiary.Number);
            return (InternalReturnMessage.TRANSACTION_ENTER_AMOUNT, 
                $"{{ \"1\": \"{_data["typedesc"]}\", \"2\": \"{MoneyFormatter.Format(_maxAmount)} {_currency}\" }}", 
                InternalSessionState.TRANSACTION_AMOUNT
            );
        }
    }
}
