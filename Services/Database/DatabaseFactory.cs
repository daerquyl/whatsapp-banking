using System.Data.Common;
using Microsoft.Data.SqlClient;
using MySqlConnector;
using Npgsql;
using Oracle.ManagedDataAccess.Client;

namespace BankingChatbotWebAPI.Services.Database;

public static class DbFactory
{
    public static DbConnection CreateConnection(string provider, string connectionString)
    {
        return provider switch
        {
            "SqlServer" => new SqlConnection(connectionString),
            "MySql" => new MySqlConnection(connectionString),
            "PostgreSql" => new NpgsqlConnection(connectionString),
            "Oracle" => new OracleConnection(connectionString),
            _ => throw new NotSupportedException($"Provider {provider} is not supported.")
        };
    }
}
