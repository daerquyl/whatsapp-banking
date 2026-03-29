namespace BankingChatbotWebAPI.Services;

public interface IWhatsappGatewaySettings
{
    string AccountSid { get; } 
    string AuthToken { get; }
    string PhoneNumber { get; } 
}