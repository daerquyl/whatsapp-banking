using BankingChatbotWebAPI.Services.Connector.Bank.Exceptions;

namespace BankingChatbotWebAPI.Services.Connector.Bank.Models;

public class Subscription
{
    public string Id { get; init; }

    public string Name { get; init; }
    public string TransactionAutorization { get; init; } = "";
    public bool TransactionEnabled => TransactionAutorization == "1";

    public Subscription(string id, string name)
    {
        Id = id ?? throw new BankModelException($"{nameof(Subscription)}: id is null");
        Name = name ?? throw new BankModelException($"{nameof(Subscription)}: name is null");
    }

    public Subscription(string id, string name, string transactionAutorization): this(id, name)
    {
        this.TransactionAutorization = transactionAutorization;
    }

    public override bool Equals(object? obj)
    {
        return obj is Subscription other && Id == other.Id;
    }

    public override int GetHashCode()
    {
        return Id?.GetHashCode() ?? 0;
    }
}
