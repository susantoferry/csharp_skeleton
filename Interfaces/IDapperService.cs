namespace AirTaskerClone_API.Interfaces;

public interface IDapperService
{
    Task<IEnumerable<T>> QueryAsync<T>(string sql, object? parameters = null);
    Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null);
    Task<int> ExecuteAsync(string sql, object? parameters = null);
    Task<T> ExecuteScalarAsync<T>(string sql, object? parameters = null);
    Task<IEnumerable<T>> StoredProcAsync<T>(string procName, object? parameters = null);
}
