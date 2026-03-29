namespace BankingChatbotWebAPI.Services.Database;
public interface IDatabaseService
{
    Task<List<T>> QueryAsync<T>(string query, object? @params=null);
    List<T> Query<T>(string query, object? @params=null);
}