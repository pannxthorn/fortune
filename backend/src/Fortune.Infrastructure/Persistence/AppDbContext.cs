using Fortune.Application.Persistence;
using Fortune.Domain.Divination.Tarot;
using Microsoft.EntityFrameworkCore;

namespace Fortune.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<TarotCardMeaning> TarotCardMeanings => Set<TarotCardMeaning>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        modelBuilder.ApplyModuleSchemas();
    }
}
