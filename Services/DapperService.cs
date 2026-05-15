using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using AirTaskerClone_API.Interfaces;

namespace AirTaskerClone_API.Services;

public class DapperService : IDapperService
{
    private readonly string _conn;

    public DapperService(IConfiguration cfg)
        => _conn = cfg.GetConnectionString("DefaultConnectionString")!;

    private IDbConnection Open() => new SqlConnection(_conn);

    public async Task<IEnumerable<T>> QueryAsync<T>(string sql, object? p = null)
    {
        using var conn = Open();
        return await conn.QueryAsync<T>(sql, p);
    }

    public async Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? p = null)
    {
        using var conn = Open();
        return await conn.QueryFirstOrDefaultAsync<T>(sql, p);
    }

    public async Task<int> ExecuteAsync(string sql, object? p = null)
    {
        using var conn = Open();
        return await conn.ExecuteAsync(sql, p);
    }

    public async Task<T> ExecuteScalarAsync<T>(string sql, object? p = null)
    {
        using var conn = Open();
        return await conn.ExecuteScalarAsync<T>(sql, p);
    }

    public async Task<IEnumerable<T>> StoredProcAsync<T>(string proc, object? p = null)
    {
        using var conn = Open();
        return await conn.QueryAsync<T>(proc, p, commandType: CommandType.StoredProcedure);
    }
}