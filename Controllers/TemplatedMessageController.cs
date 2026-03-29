using BankingChatbotWebAPI.Controllers.Models;
using BankingChatbotWebAPI.Services;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal;
using Microsoft.AspNetCore.Mvc;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

[ApiController]
[Route("api/[controller]")]
public class TemplatedMessageWebHookController : ControllerBase
{
    private readonly IConversationalEngine _conversationalEngine;
    private readonly IWhatsappGatewaySettings _whatsappGatewaySettings;

    public TemplatedMessageWebHookController(IConversationalEngine conversatinalEngine, 
    IWhatsappGatewaySettings whatsappGatewaySettings)
    {
        _conversationalEngine = conversatinalEngine;
        _whatsappGatewaySettings = whatsappGatewaySettings;
    }

    // Endpoint to handle incoming WhatsApp messages
    [HttpPost("receive")]
    public async Task<IActionResult> ReceiveWhatsappMessage([FromForm] IncomingMessage message)
    {
        var messageText = message.Body;
        var fromNumber = message.From;
        var originalNumber = message.From;

        try
        {
            Console.WriteLine($"Responding to {message.From}: {message.Body}");

            // Process Message
            var response = await _conversationalEngine.ProcessUserInput(fromNumber.Replace("whatsapp:+",""), messageText);

            foreach (var responseMessage in response.Messages)
            {
                Console.WriteLine(responseMessage);
                SendWhatsAppTemplateMessage(originalNumber, responseMessage, response.Variables);
            }

            var twiml = new Twilio.TwiML.MessagingResponse();
            return Content(twiml.ToString(), "application/xml");
        }
        catch (InternalIncomingMessageHandlerException ex)
        {
            Console.WriteLine($"{ex.Message}", ex);
            SendWhatsappErrorMessage(originalNumber);

            foreach (var responseMessage in ex.Messages)
            {
                Console.WriteLine(responseMessage);
                SendWhatsAppTemplateMessage(originalNumber, responseMessage);
            }

            var twiml = new Twilio.TwiML.MessagingResponse();
            return Content(twiml.ToString(), "application/xml");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{ex.Message}", ex);
            SendWhatsappErrorMessage(originalNumber);

            var twiml = new Twilio.TwiML.MessagingResponse();
            return Content(twiml.ToString(), "application/xml");
        }
    }

    private string SendWhatsAppTemplateMessage(string toNumber, string templateSid, string? templateVariables = null)
    {
        string accountSid = _whatsappGatewaySettings.AccountSid;
        string authToken = _whatsappGatewaySettings.AuthToken;
        TwilioClient.Init(accountSid, authToken);

        try
        {
            var message = templateVariables is null
                ? MessageResource.Create(
                    from: new PhoneNumber($"whatsapp:{_whatsappGatewaySettings.PhoneNumber}"), // Twilio WhatsApp sandbox number
                    to: new PhoneNumber($"{toNumber}"),
                    contentSid: templateSid
                )
                : MessageResource.Create(
                    from: new PhoneNumber($"whatsapp:{_whatsappGatewaySettings.PhoneNumber}"), // Twilio WhatsApp sandbox number
                    to: new PhoneNumber($"{toNumber}"),
                    contentSid: templateSid,
                    contentVariables: templateVariables
                );

            Console.WriteLine($"Message sent! SID: {message.Sid}");
            return message.Sid;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending template message: {ex.Message}");
            throw;
        }
    }

    private void SendWhatsappErrorMessage(string toNumber)
    {
        string accountSid = _whatsappGatewaySettings.AccountSid;
        string authToken = _whatsappGatewaySettings.AuthToken;
        TwilioClient.Init(accountSid, authToken);

        try
        {
            var message = MessageResource.Create(
                from: new PhoneNumber($"whatsapp:{_whatsappGatewaySettings.PhoneNumber}"), // Twilio WhatsApp sandbox number
                to: new PhoneNumber($"{toNumber}"),
                contentSid: InternalReturnMessage.ERROR_MESSAGE
            );

            Console.WriteLine($"Error Message sent! SID: {message.Sid}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error sending error message: {ex.Message}");
        }
    }
}