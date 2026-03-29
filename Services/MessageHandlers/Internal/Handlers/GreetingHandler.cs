using System;
using System.Threading.Tasks;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers
{
    /// <summary>
    /// Handles the greeting logic at the entry point of a chatbot session.
    /// </summary>
    public class GreetingHandler : BaseStateBasedInternalComingMessageHandler
    {
        private readonly ICBSService _bankService;

        public GreetingHandler(ICBSService bankService)
        {
            _bankService = bankService;
        }

        public override InternalSessionState State => InternalSessionState.GREETING;

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            Console.WriteLine("IN GREETING");

            // Check if the flow originates from the CGU confirmation page
            bool originIsCGU = text == "Confirmer CGU";

            // Retrieve CGU confirmation object
            _data.TryGetValue("cgu", out var cguObj);
            var cgu = cguObj as CGU;

            if (cgu is null)
            {
                return (InternalReturnMessage.T_CGU_MENU, null, InternalSessionState.GREETING);
            }

            // Check if user is subscribed (identified client)
            _data.TryGetValue("subscription", out var subObj);
            var subscription = subObj as Subscription;

            if (subscription is null)
            {
                // Visitor user menu depending on CGU flow origin
                var visitorMenu = originIsCGU
                    ? InternalReturnMessage.T_PRINCIPAL_MENU_VISITOR_LIGHT
                    : InternalReturnMessage.T_PRINCIPAL_MENU_VISITOR;

                return (visitorMenu, null, InternalSessionState.PRINCIPAL_MENU);
            }
            else
            {
                // Identified client menu depending on CGU flow origin
                var menu = originIsCGU
                    ? string.IsNullOrEmpty(subscription.Name) ? InternalReturnMessage.T_PRINCIPAL_MENU_LIGHT : InternalReturnMessage.T_PRINCIPAL_MENU_LIGHT_NAMED
                    : string.IsNullOrEmpty(subscription.Name) ? InternalReturnMessage.T_PRINCIPAL_MENU : InternalReturnMessage.T_PRINCIPAL_MENU_NAMED;

                var variables = $"{{ \"1\": \"{subscription.Name}\" }}";

                return (menu, variables, InternalSessionState.PRINCIPAL_MENU);
            }
        }
    }
}
