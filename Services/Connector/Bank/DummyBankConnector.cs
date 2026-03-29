using System;
using AutoFixture;
using System.Collections.Generic;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using System.Linq;
using Microsoft.Identity.Client;
using System.Collections.Concurrent;

namespace BankingChatbotWebAPI.Services.Connector.Bank;

public class DummyBankConnector : ICBSService
{
    private readonly List<Account> _accounts;
    private readonly ConcurrentDictionary<string, Subscription> _subscriptions;
    private readonly ConcurrentDictionary<string, CGU> _cgus;

    public DummyBankConnector()
	{
        _accounts = new List<Account>
        {
            new Account { Name = "Said Al Hussein", Number = "123456"},
            new Account { Name = "Said Al Hussein", Email = "demo@bankix.com"},
            new Account { Name = "Utilisateur Airtel", Email = "user@airtel.com"}
        };

        _subscriptions = new ConcurrentDictionary<string, Subscription>();
        _subscriptions.TryAdd("18732881603", new Subscription(Guid.NewGuid().ToString(), "Yanness ALLABI") { TransactionAutorization = "1"});

        _cgus = new ConcurrentDictionary<string, CGU>();
    }

    public Task<Account?> GetAccountByNumberOrEmail(string number, string email)
    {
        var account = _accounts.FirstOrDefault(a =>
            string.Equals(a.Number, number, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(a.Email, email, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(account);
    }


    //OTP should be validated first
    public Task<bool> CreateSubscription(string associationNumber, Account account)
    {
        var subscription = new Subscription(Guid.NewGuid().ToString(), account.Name)
        {
            TransactionAutorization = "1",
        };

        var added = _subscriptions.TryAdd(associationNumber, subscription);

        // If already exists, validate it's for the same account
        if (!added && _subscriptions.TryGetValue(associationNumber, out var existing))
        {
            if (existing != null)
                return Task.FromResult(true); // Already registered to the same account

            return Task.FromResult(false); // Conflict
        }

        return Task.FromResult(true);
    }

    public Task<bool> ConfirmCGU(string forNumber)
    {
        var added = _cgus.TryAdd(forNumber, new CGU { Confirmed = true});

        if (!added && _cgus.TryGetValue(forNumber, out var existing))
        {
            if (existing != null)
                return Task.FromResult(true);

            return Task.FromResult(false); // Conflict
        }

        return Task.FromResult(true);
    }

    public Task<Subscription?> GetSubscription(string fromNumber)
    {
        _subscriptions.TryGetValue(fromNumber, out var subscription);
        return Task.FromResult(subscription);
    }

    public Task<CGU?> GetCGU(string fromNumber)
    {
        _cgus.TryGetValue(fromNumber, out var cgu);
        return Task.FromResult(cgu);
    }

    public async Task<AccountBalance> GetAccountBalance(string fromNumber, string accountNumber)
    {
        var fixture = new Fixture();

        // Customize fixture to generate realistic values for AccountBalance
        fixture.Customize<AccountBalance>(composer =>
            composer.With(ab => ab.Amount, "100 500")
                    .With(ab => ab.Currency, "FCFA")
                    .With(ab => ab.From, "2024-12-04")
                    .With(ab => ab.Account, "0123493900"));

        var accountBalance = fixture.Create<AccountBalance>();

        return accountBalance;
    }

    public async Task<AccountRIB> GetAccountRIB(string fromNumber, string accountNumber)
    {
        var fixture = new Fixture();

        fixture.Customize<AccountRIB>(composer =>
           composer.With(rib => rib.Title, "Ibrahim Gningue")
                   .With(rib => rib.RIB, "12345678901234567890")
                   .With(rib => rib.IBAN, "CI763000400000130123493900")
                   .With(rib => rib.BIC, "BGPAXXXX")
                   .With(rib => rib.Etat, "Actif"));


        var accountBalance = fixture.Create<AccountRIB>();

        return accountBalance;
    }

    public async Task<AccountManager> GetAccountManager(string fromNumber)
    {
        var fixture = new Fixture();

        fixture.Customize<AccountManager>(composer =>
            composer.With(manager => manager.Fullname, "Alice TRAORE")
                    .With(manager => manager.Contact, "+2250707123456")
                    .With(manager => manager.Address, "123 Main Street, Cityville")
                    .With(manager => manager.Whatsapp, "+18732881603")
                    .With(manager => manager.Email, "alice.traore@bankix.net"));

        var accountManager = fixture.Create<AccountManager>();

        return accountManager;
    }

    public Task<UnpaidSummary> GetUnpaidBalance(string fromNumber, string accountNumber)
    {
        throw new NotImplementedException();
    }

    public async Task<List<Account>> ListAccounts(string fromNumber)
    {
        var fixture = new Fixture();
        var accounts = fixture.CreateMany<Account>(2);

        return accounts.ToList();
    }

    public async Task<IEnumerable<AccountHistoryLine>> GetAccountHistory(string fromNumber, string accountNumber)
    {
        var fixture = new Fixture();

        var historyLines = new List<AccountHistoryLine>
        {
            new AccountHistoryLine("150.00", "Débit", "2024-12-01", "Paiement pour les courses", "CFA"),
            new AccountHistoryLine("2000.00", "Crédit", "2024-11-30", "Dépôt de salaire", "CFA"),
            new AccountHistoryLine("50.00", "Débit", "2024-11-29", "Dépense pour le carburant", "CFA"),
            new AccountHistoryLine("100.00", "Débit", "2024-11-28", "Dîner au restaurant", "CFA"),
            new AccountHistoryLine("500.00", "Crédit", "2024-11-27", "Rembourser un fournisseur", "CFA"),
            new AccountHistoryLine("20.00", "Débit", "2024-11-26", "Frais abonnement", "CFA"),
            new AccountHistoryLine("100.00", "Crédit", "2024-11-25", "Récompense cashback", "CFA"),
            new AccountHistoryLine("300.00", "Débit", "2024-11-24", "Achat électronique", "CFA")
        };

        return historyLines;
    }

    public async Task<List<TransactionBeneficiary>> GetTransactionBeneficiaries(string fromNumber, TransactionType type)
    {
        if(type == TransactionType.WALLET)
        {
            return new List<TransactionBeneficiary>
            {
                new TransactionBeneficiary("Cherifou Tchagbele", "1"),
                new TransactionBeneficiary("Balla Gningue", "2"),
                new TransactionBeneficiary("Ibrahima Diao", "3"),
                new TransactionBeneficiary("Tarik Ramadan", "4"),
                new TransactionBeneficiary("Saliou Sall", "5"),
                new TransactionBeneficiary("Jerome Duvert", "6"),
                new TransactionBeneficiary("Hilary Lounge", "7"),
                new TransactionBeneficiary("Kodjo Hounake", "8"),
            };
        }

        return new List<TransactionBeneficiary>
        {
            new TransactionBeneficiary("Betty Sy", "1"),
            new TransactionBeneficiary("Ramatoulaye Ndiaye", "2"),
            new TransactionBeneficiary("Fatma Faye", "3"),
            new TransactionBeneficiary("Joseph ALLABI", "4"),
        };
        
    }

    public async Task<List<TransactionWalletOperator>> GetTransactionWalletOperators()
    {
        var operators = new List<TransactionWalletOperator>
        {
            new TransactionWalletOperator("Orange Money", "1"),
            new TransactionWalletOperator("Wave mobile", "2"),
        };

        return operators;
    }

    public async Task<List<TransactionInvoiceOperator>> GetTransactionInvoiceOperators()
    {
        var operators = new List<TransactionInvoiceOperator>
        {
            new TransactionInvoiceOperator("Senelec", "1"),
            new TransactionInvoiceOperator("Sen'Eau", "2"),
        };

        return operators;
    }
}

