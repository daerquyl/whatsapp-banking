using AutoFixture;
using BankingChatbotWebAPI.Services.Connector.Bank.Models;
using BankingChatbotWebAPI.Services.Database;

namespace BankingChatbotWebAPI.Services.Connector.Bank;

public class SqlBankConnector : ICBSService
{
    private const string SUBSCRIPTION_QUERY = $@"SELECT a.nom AS {nameof(Subscription.Name)},
    a.autorisation_transaction AS {nameof(Subscription.TransactionAutorization)}
    FROM abonne a 
    WHERE a.mobile = @client AND a.ETAT = 'ACTIF'";

    private const string ACCOUNT_BALANCE_QUERY = $@"SELECT c.solde AS {nameof(AccountBalance.Amount)}, 
    'CFA' AS {nameof(AccountBalance.Currency)}, 
    '29/11/2024' AS ""{nameof(AccountBalance.From)}"" 
    FROM compte c
    JOIN abonne a on c.cif_no = a.code AND c.ETAT = 'ACTIF' AND a.ETAT = 'ACTIF' AND c.type = @account
    WHERE a.mobile = @client";

    private const string ACCOUNT_RIB_QUERY = $@"SELECT c.libelle AS {nameof(AccountRIB.Title)}, 
        'SGBASWXXX' AS {nameof(AccountRIB.BIC)},
        c.numero AS {nameof(AccountRIB.RIB)},
        'FR W0001 2998393 9233' AS {nameof(AccountRIB.IBAN)},
        c.ETAT AS {nameof(AccountRIB.Etat)}
        FROM compte c 
        JOIN abonne a on c.cif_no = a.code AND a.ETAT = 'ACTIF' AND c.type = @account
        WHERE a.mobile = @client";

    private const string ACCOUNT_MANAGER_QUERY = $@"SELECT g.nom_gestionnaire AS {nameof(AccountManager.Fullname)}, 
        'Agence Roume 01' AS {nameof(AccountManager.Address)},
        g.telephone AS {nameof(AccountManager.Contact)},
        g.email AS {nameof(AccountManager.Email)},
        g.telephone AS {nameof(AccountManager.Whatsapp)}
        FROM gestionnaires g
        JOIN abonne a on g.code_gestionnaire = a.code_gestionnaire AND a.ETAT = 'ACTIF'
        WHERE a.mobile = @client";

    private const string ACCOUNT_HISTORY_QUERY = $@"SELECT m.montant AS {nameof(AccountHistoryLine.Amount)}, 
        m.sens AS {nameof(AccountHistoryLine.Type)},
        m.date_operation AS {nameof(AccountHistoryLine.Date)},
        m.description AS {nameof(AccountHistoryLine.Description)},
        'CFA' AS  {nameof(AccountHistoryLine.Currency)}
        FROM compte c 
        JOIN abonne a ON c.cif_no = a.code 
        AND a.ETAT = 'ACTIF' AND c.ETAT = 'ACTIF' 
        AND c.type = @account
        JOIN mouvement m ON m.numero_compte = c.numero
        WHERE a.mobile = @client
        LIMIT 10";

    private readonly IDatabaseService _databaseService;

    public SqlBankConnector(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    public async Task<Subscription?> GetSubscription(string fromNumber)
    {
        var subscription = await _databaseService.QueryAsync<Subscription>(SUBSCRIPTION_QUERY, new
        {
            client = fromNumber,
        });

        return subscription?.FirstOrDefault();
    }

    public async Task<AccountBalance?> GetAccountBalance(string fromNumber, string accountType)
    {
        var account = GetAccount(accountType);

        var accountBalance = await _databaseService.QueryAsync<AccountBalance>(ACCOUNT_BALANCE_QUERY, new
        {
            account = account,
            client = fromNumber,
        });

        return accountBalance?.FirstOrDefault();
    }

    public async Task<AccountRIB?> GetAccountRIB(string fromNumber, string accountType)
    {
        var account = GetAccount(accountType);

        var accountRIB = await _databaseService.QueryAsync<AccountRIB>(ACCOUNT_RIB_QUERY, new
        {
            account = account,
            client = fromNumber,
        });

        return accountRIB?.FirstOrDefault();
    }

    public async Task<AccountManager?> GetAccountManager(string fromNumber)
    {
        var accountManager = await _databaseService.QueryAsync<AccountManager>(ACCOUNT_MANAGER_QUERY, new
        {
            client = fromNumber,
        });

        return accountManager?.FirstOrDefault();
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

    public async Task<IEnumerable<AccountHistoryLine>> GetAccountHistory(string fromNumber, string accountType)
    {
        var account = GetAccount(accountType);

        var historyLines = await _databaseService.QueryAsync<AccountHistoryLine>(ACCOUNT_HISTORY_QUERY, new
        {
            client = fromNumber,
            account = account,
        });

        return historyLines;
    }

    public async Task<List<TransactionBeneficiary>> GetTransactionBeneficiaries(string fromNumber, TransactionType type)
    {
        if (type == TransactionType.WIRE_TRANSFERT)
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

    private string GetAccount(string accountType)
    {
        string account = "COMPTE COURANT";
        if (accountType == "1" || accountType == "Compte Epargne")
        {
            account = "COMPTE EPARGNE";
        }

        return account;
    }

    public Task<Account?> GetAccountByNumberOrEmail(string number, string email)
    {
        throw new NotImplementedException();
    }

    public Task<bool> CreateSubscription(string fromNumber, Account account)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ConfirmCGU(string fromNumber)
    {
        throw new NotImplementedException();
    }

    public Task<CGU?> GetCGU(string fromNumber)
    {
        throw new NotImplementedException();
    }
}

