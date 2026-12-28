namespace Fortune.Application.Persistence;

/// <summary>
/// The write side of the database (EF Core). Each module adds its own DbSets here,
/// and its entities map to that module's PostgreSQL schema.
/// </summary>
public interface IAppDbContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
