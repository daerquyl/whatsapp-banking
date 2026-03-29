using BankingChatbotWebAPI.Controllers.Models;
using BankingChatbotWebAPI.Services;
using BankingChatbotWebAPI.Services.Database;
using BankingChatbotWebAPI.Services.MessageHandlers.Internal;
using Google.Cloud.Dialogflow.V2;
using Microsoft.AspNetCore.Mvc;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

[ApiController]
[Route("api/[controller]")]
public class ExternalServiceController : ControllerBase
{
    private readonly ICBSService _bankService;

    public ExternalServiceController(ICBSService bankService)
    {
        _bankService = bankService;
    }

    [HttpPost("lookup")]
    public async Task<IActionResult> LookupAccount([FromBody] AccountLookupRequest request)
    {
        var account = await _bankService.GetAccountByNumberOrEmail(request.Number, request.Email);

        if (account == null)
            return NotFound();

        return Ok();
    }

    [HttpPost("associate")]
    public async Task<IActionResult> AssociateWhatsappNumber([FromBody] AccountLookupRequest request)
    {
        var account = await _bankService.GetAccountByNumberOrEmail(request.Number, request.Email);

        if (account == null)
            return NotFound();

        var done = await _bankService.CreateSubscription(request.AssociationNumber, account);

        return done ? Ok() : StatusCode(500, "Failed to associate WhatsApp number with the account.");
    }

    [HttpPost("cgu/{forNumber}")]
    public async Task<IActionResult> ConfirmerCGU(string forNumber)
    {
        var done = await _bankService.ConfirmCGU(forNumber);

        return done ? Ok() : StatusCode(500, "Failed to confirm CGU.");
    }

}