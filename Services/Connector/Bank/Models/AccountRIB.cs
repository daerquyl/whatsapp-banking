using BankingChatbotWebAPI.Services.Connector.Bank.Exceptions;

namespace BankingChatbotWebAPI.Services.Connector.Bank.Models;

public class AccountRIB
{
    public string Title { get; init; }
    public string RIB { get; init; }
    public string? IBAN { get; init; }
    public string? BIC { get; init; }
    public string Etat { get; init; }

    public AccountRIB()
    {
        
    }

    public AccountRIB(string title, string rib, string? iban, string? bic, string etat)
    {
        if(title is null || rib is null || etat is null)
        {
            throw new BankModelException($"{nameof(AccountRIB)} Model arguments {nameof(title)} or {nameof(rib)} or {nameof(etat)} are null");
        }

        this.Title = title;
        this.RIB = rib;
        this.IBAN = iban;
        this.BIC = bic;
        this.Etat = etat;
    }
}
