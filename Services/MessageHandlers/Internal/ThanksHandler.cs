using System;

namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
	public class ThanksHandler : BaseStateBasedInternalComingMessageHandler
	{
		public ThanksHandler()
		{
		}

        public override InternalSessionState State => InternalSessionState.THANKS;


        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return (InternalReturnMessage.PRINCIPAL_MENU_THANKS, "{}", InternalSessionState.PRINCIPAL_MENU);
        }
    }
}

