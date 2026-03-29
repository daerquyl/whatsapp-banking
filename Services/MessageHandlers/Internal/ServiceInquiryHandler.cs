
namespace BankingChatbotWebAPI.Services.MessageHandlers.Internal
{
    public class ServiceInquiryHandler : BaseStateBasedInternalComingMessageHandler
    {
        public override InternalSessionState State => InternalSessionState.SERVICE_PRINCIPAL_MENU;

        private readonly string _loan_simulator_url;
        private readonly string _contact_update_url;
        private readonly string _meeting_request_url;
        private readonly string _branches_list_url;
        private readonly ICBSService _bankService;

        public ServiceInquiryHandler(ICBSService bankService)
        {
            _bankService = bankService;
            _contact_update_url = "https://www.google.com/";
            _loan_simulator_url = "https://www.banqueatlantique.net/simulateur-de-credit/";
            _meeting_request_url = "https://calendly.com/";
            _branches_list_url = "https://bis-bank.com/index.php/liste-des-agences-de-la-bis/";
        }

        public override async Task<(string Message, string? Variables, InternalSessionState NextState)> Handle(string sessionId, string text)
        {
            return text switch
            {
                "1" => (InternalReturnMessage.ACCOUNT_INQUIRY_CHOOSE_ACCOUNT, "{}", InternalSessionState.SERVICE_INQUIRY_CARD_REQUEST_CONFIRMATION),
                "2" => (InternalReturnMessage.SERVICE_INQUIRY_CHEQUE_MENU, "{}", InternalSessionState.SERVICE_INQUIRY_CHEQUE_REQUEST_CONFIRMATION),
                "3" => (InternalReturnMessage.ACCOUNT_INQUIRY_CHOOSE_ACCOUNT, "{}", InternalSessionState.SERVICE_CARD_BLOCK_CONFIRMATION),
                "4" => (InternalReturnMessage.ACCOUNT_INQUIRY_CHOOSE_ACCOUNT, "{}", InternalSessionState.SERVICE_CARD_UNBLOCK_CONFIRMATION),
                "5" => (InternalReturnMessage.SERVICE_CONTACT_UPDATE_URL, $"{{ \"1\": \"{_contact_update_url}\" }}", InternalSessionState.THANKS),
                "6" => (InternalReturnMessage.SERVICE_MEETING_REQUEST_URL, $"{{ \"1\": \"{_meeting_request_url}\" }}", InternalSessionState.THANKS),
                "7" => (InternalReturnMessage.SERVICE_LOAN_SIMULATOR_URL, $"{{ \"1\": \"{_loan_simulator_url}\" }}", InternalSessionState.THANKS),
                "8" => (InternalReturnMessage.SERVICE_SKIP_LINE_BRANCHES_CHOICES, $"{{ \"1\": \"{_branches_list_url}\" }}", InternalSessionState.SERVICE_SKIP_LINE_REQUEST),
                "9" => (InternalReturnMessage.SERVICE_REQUEST_TRACKING, "{}", InternalSessionState.SERVICE_REQUEST_TRACKING),
                "10" => (string.IsNullOrEmpty(_data["subscriptionname"]?.ToString()) ? InternalReturnMessage.T_PRINCIPAL_MENU : InternalReturnMessage.T_PRINCIPAL_MENU_NAMED, $"{{ \"1\": \"{_data["subscriptionname"]}\" }}", InternalSessionState.PRINCIPAL_MENU),
                
                _ => (InternalReturnMessage.DEFAULT_NO_MATCH_MESSAGE, "{}", InternalSessionState.SERVICE_PRINCIPAL_MENU)
            };
        }
    }
}
