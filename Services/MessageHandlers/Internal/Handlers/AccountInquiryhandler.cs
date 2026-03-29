using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    public class AccountInquiryHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.ACCOUNT_INQUIRY_PRINCIPAL_MENU;

        private readonly ICBSService _bankService;

        public AccountInquiryHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return text switch
            {
                "1" => (InternalReturnMessage.ACCOUNT_CHOICE, "{}", InternalSessionState.ACCOUNT_INQUIRY_BALANCE),
                "2" => (InternalReturnMessage.ACCOUNT_CHOICE, "{}", InternalSessionState.ACCOUNT_INQUIRY_RIB),
                "3" => (InternalReturnMessage.ACCOUNT_CHOICE, "{}", InternalSessionState.ACCOUNT_INQUIRY_HISTORY),
                "4" => (InternalReturnMessage.ACCOUNT_MANAGER_DISPLAY, await GetAccountManagerDetails(sessionId), InternalSessionState.THANKS),
                "5" => (InternalReturnMessage.T_PRINCIPAL_MENU_LIGHT, $"{{ \"1\": \"{_data["subscriptionname"]}\" }}", InternalSessionState.PRINCIPAL_MENU),

                _ => (InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.ACCOUNT_INQUIRY_PRINCIPAL_MENU)
            };
        }

        private async Task<string> GetAccountManagerDetails(string sessionId)
        {
            var accountManager = await _bankService.GetAccountManager(sessionId);

            if (accountManager is null)
            {
                throw new BankDataNotFoundException($"No account manager details found for sessionId {sessionId}", null);
            }

            return ProcessTemplate(accountManager);
        }


        private string ProcessTemplate(AccountManager manager)
        {
            var variables = $"{{ \"1\": \"{manager.Fullname}\", \"2\": \"+{manager.Contact}\", \"3\": \"{manager.Address}\", \"4\": \"{manager.Whatsapp}\", \"5\": \"{manager.Email}\" }}";
            return variables;
        }
    }
}
