using System;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
	public class PrincipalMenuHandler : BaseStateBasedInternalComingMessageHandler
	{
        public override InternalSessionState State => InternalSessionState.PRINCIPAL_MENU;

        private readonly ICBSService _bankService;

        public PrincipalMenuHandler(ICBSService bankService)
		{
            _bankService = bankService;
		}

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            var subscription = _data["subscription"] as Subscription;

            var isVisitor = subscription is null;
            if (!isVisitor)
            {
                _data.Remove("subscriptionname");
                _data.Add("subscriptionname", subscription?.Name);
            }
            
            return text switch
            {
                "1" => (InternalReturnMessage.ACCOUNT_INQUIRY_MENU, "{}", InternalSessionState.ACCOUNT_INQUIRY_PRINCIPAL_MENU),
                /*Gestion des transactions*/"2" => await HandleTransactionChoice(subscription),
                "3" => (InternalReturnMessage.CLAIM_MENU, "{}", InternalSessionState.CLAIM_PRINCIPAL_MENU),
                "4" => (InternalReturnMessage.CREDIT_SIMULATION_MENU, "{}", InternalSessionState.FORM_RETURN),
                /*Autres services*/"5" => (InternalReturnMessage.OTHER_SERVICES_MENU, "{}", InternalSessionState.SERVICE_PRINCIPAL_MENU),
                "6" => (InternalReturnMessage.ACCOUNT_OPENING_MENU, "{}", InternalSessionState.FORM_RETURN),
                "7" => (InternalReturnMessage.NUMBER_LINKINK_START, $"{{ \"1\": \"{sessionId}\"}}", InternalSessionState.FORM_RETURN),
                _ => (isVisitor ? InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE_VISITOR : InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.PRINCIPAL_MENU)
            };
        }

        private async Task<(string PRINCIPAL_MENU_ACCOUNT_INQUIRY_CHOICES, string, InternalSessionState ACCOUNT_INQUIRY_PRINCIPAL_MENU)> HandleTransactionChoice(Subscription? subscription)
        {
            if (subscription == null || !subscription.TransactionEnabled){
                return (InternalReturnMessage.TRANSACTION_NOT_ENABLED, "{}", InternalSessionState.THANKS);
            }

            return (InternalReturnMessage.TRANSACTION_MENU, "{}", InternalSessionState.TRANSACTION_PRINCIPAL_MENU);
        }
    }
}

