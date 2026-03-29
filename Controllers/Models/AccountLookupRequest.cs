using System;
using System.ComponentModel.DataAnnotations;

namespace BankingChatbotWebAPI.Controllers.Models;

public record AccountLookupRequest(string? Email, string? Number, string? AssociationNumber)
{
}