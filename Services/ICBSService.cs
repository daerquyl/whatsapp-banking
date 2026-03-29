using BankingChatbotWebAPI.Services.Connector.Bank.Models;

namespace BankingChatbotWebAPI.Services;

public enum TransactionType{
    WIRE_TRANSFERT = 0,
    WALLET,
    INVOICE_PAYMENT
}

public interface ICBSService
{
    Task<Account?> GetAccountByNumberOrEmail(string number, string email);
    Task<Subscription?> GetSubscription(string fromNumber);
    Task<bool> CreateSubscription(string fromNumber, Account account);

    Task<bool> ConfirmCGU(string fromNumber);
    Task<CGU?> GetCGU(string fromNumber);

    Task<AccountManager?> GetAccountManager(string fromNumber);
    Task<AccountRIB?> GetAccountRIB(string fromNumber, string accountNumber);
    Task<AccountBalance?> GetAccountBalance(string fromNumber, string accountNumber);
    Task<IEnumerable<AccountHistoryLine>> GetAccountHistory(string fromNumber, string accountNumber);

    Task<UnpaidSummary> GetUnpaidBalance(string fromNumber, string accountNumber);
    Task<List<Account>> ListAccounts(string fromNumber);
    Task<List<TransactionBeneficiary>> GetTransactionBeneficiaries(string fromNumber, TransactionType type);
    Task<List<TransactionWalletOperator>> GetTransactionWalletOperators();
    Task<List<TransactionInvoiceOperator>> GetTransactionInvoiceOperators();
}
