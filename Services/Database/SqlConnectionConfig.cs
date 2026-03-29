using System.Data.Common;

namespace BankingChatbotWebAPI.Services.Database;
public class SqlConnectionConfig
{
    public SqlConnectionConfig(string provider, string connectionString)
    {
        if(provider is null || connectionString is null){
            throw new ArgumentNullException("Database settings are not complete.");
        }

        this.Provider = provider;
        this.ConnectionString = connectionString;
    }

    public string ConnectionString { get; set; }
    public string Provider  { get; set; }
}
