using System;
using System.Linq;
using System.Collections.Generic;
using BankingChatbotWebAPI.Services.Connector.Bank.Exceptions;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class AccountBalanceHandler : BaseStateBasedInternalComingMessageHandler
    {
        private readonly ICBSService _bankService;

        public AccountBalanceHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override InternalSessionState State => InternalSessionState.ACCOUNT_INQUIRY_BALANCE;

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            if (text is null)
            {
                throw new WrongUserInputException(nameof(InternalSessionState.ACCOUNT_INQUIRY_BALANCE));
            }

            return await GetAccountBalance(sessionId, text);
        }

        private async Task<(string Message, string? Variables, InternalSessionState NextState)> GetAccountBalance(string sessionId, string accountType)
        {
            var balance = await _bankService.GetAccountBalance(sessionId, accountType);

            if (balance is null)
            {
                //throw new BankDataNotFoundException($"No balance details found for Account {account} and sessionId {sessionId}", null);
                return (InternalReturnMessage.ACCOUNT_NO_ACTIVE, ProcessTemplate(balance, accountType), InternalSessionState.ACCOUNT_INQUIRY_BALANCE);
            }

            return (InternalReturnMessage.ACCOUNT_BALANCE_DISPLAY, ProcessTemplate(balance, accountType), InternalSessionState.THANKS);
        }

        private string ProcessTemplate(AccountBalance? balance, string accountType)
        {
            var variables = $"{{ \"1\": \"{accountType}\", \"2\": \"{MoneyFormatter.Format(balance.Amount)}\", \"3\": \"{balance.Currency}\", \"4\": \"{balance.Account}\", \"5\": \"{balance.From}\" }}";
            Console.WriteLine(variables);
            return variables;
        }
    }
}
