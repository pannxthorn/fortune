namespace Fortune.Application.Persistence;

/// <summary>
/// The read side of the database (Dapper). Queries map snake_case columns to PascalCase properties.
/// </summary>
public interface IReadDbConnection
{
    Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters, CancellationToken cancellationToken);

    Task<T?> QuerySingleOrDefaultAsync<T>(string sql, object? parameters, CancellationToken cancellationToken);
}
