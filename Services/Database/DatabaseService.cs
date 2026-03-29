using Dapper;
using System.Data.SqlClient;
using System.Transactions;

namespace BankingChatbotWebAPI.Services.Database;

public class DatabaseService : IDatabaseService
{
    private SqlConnectionConfig _connectionConfig;

    public DatabaseService(SqlConnectionConfig connectionConfig)
    {
        _connectionConfig = connectionConfig;
    }

    public async Task<List<T>> QueryAsync<T>(string query, object? @params = null)
    {
        var data = new List<T>();
        using var _dbConnection = DbFactory.CreateConnection(_connectionConfig.Provider, _connectionConfig.ConnectionString);
        await _dbConnection.OpenAsync();
        using (var trans = _dbConnection.BeginTransaction(System.Data.IsolationLevel.Snapshot))
        try
        {
            if (@params is null)
            {
                data = (await _dbConnection.QueryAsync<T>(query, transaction: trans, commandTimeout: 60)).AsList();
            }
            else
            {
                data = (await _dbConnection.QueryAsync<T>(query, @params, transaction: trans, commandTimeout: 60)).AsList();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(query + System.Environment.NewLine + ex.Message);
        }

        return data;
    }

    public List<T> Query<T>(string query, object? @params = null)
    {
        var data = new List<T>();
        using var _dbConnection = DbFactory.CreateConnection(_connectionConfig.Provider, _connectionConfig.ConnectionString);
        _dbConnection.Open();
        using var trans = _dbConnection.BeginTransaction(System.Data.IsolationLevel.Snapshot);
        try
        {
            if (@params is null)
            {
                data = _dbConnection.Query<T>(query, transaction: trans, commandTimeout: 60).AsList();
            }
            else
            {
                data = _dbConnection.Query<T>(query, @params, transaction: trans, commandTimeout: 60).AsList();
            }
        }
        catch (Exception ex)
        {
            throw new Exception(query + System.Environment.NewLine + ex.Message);
        }
        
        return data;
    }
}