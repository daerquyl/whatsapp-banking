using System;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal.Exceptions;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal.Handlers;
    
public class FormReturnHandler : BaseStateBasedInternalComingMessageHandler
{

    public override InternalSessionState State => InternalSessionState.FORM_RETURN;

    public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
    {
        var subscription = _data["subscription"] as Subscription;

        if (subscription is null)
        {
            // Visitor user menu depending on CGU flow origin
            var visitorMenu = InternalReturnMessage.T_PRINCIPAL_MENU_VISITOR_LIGHT;

            return (
                visitorMenu,
                null,
                InternalSessionState.PRINCIPAL_MENU
            );
        }
        else
        {
            // Identified client menu depending on CGU flow origin
            var menu = string.IsNullOrEmpty(subscription.Name) ? InternalReturnMessage.T_PRINCIPAL_MENU_LIGHT : InternalReturnMessage.T_PRINCIPAL_MENU_LIGHT_NAMED;

            var variables = $"{{ \"1\": \"{subscription.Name}\" }}";

            return (
                menu,
                variables,
                InternalSessionState.PRINCIPAL_MENU
            );
        }
    }
}
