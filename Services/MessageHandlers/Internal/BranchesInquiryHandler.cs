using System;
using System.Linq;
using System.Collections.Generic;
using BankingChatbotWebAPI.Services.Connector.Bank.Exceptions;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class BranchesInquiryHandler : BaseStateBasedInternalComingMessageHandler
    {
        private readonly ICBSService _bankService;

        public BranchesInquiryHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override InternalSessionState State => InternalSessionState.BRANCH_PRINCIPAL_MENU;

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.GREETING));
            }
            
            if(text == "Agences")
            {
                var url = "https://bis-bank.com/index.php/liste-des-agences-de-la-bis/";
                return (InternalReturnMessage.BRANCH_LOCALIZATION_TEMPLATE, $"{{ \"1\": \"{url}\" }}", InternalSessionState.THANKS);
            }else{
                var url = "https://bis-bank.com/index.php/liste-des-agences-de-la-bis/";
                return (InternalReturnMessage.GAB_LOCALIZATION_TEMPLATE, $"{{ \"1\": \"{url}\" }}", InternalSessionState.THANKS);
            }
        }
    }
}
