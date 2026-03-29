namespace BankingChatbotWebAPI.Services.Gateways;

public class TwilioSettings : IWhatsappGatewaySettings
{
    public string AccountSid { get; } 
    public string AuthToken { get; }
    public string PhoneNumber { get; } 

    public TwilioSettings()
    {
        this.AccountSid = "ACc63190db033144972f33fcf1db39839c";
        this.AuthToken = "28dd054574ea4d4ea7f5d9ef8ab77690";
        this.PhoneNumber = "+14155238886";
    }
}