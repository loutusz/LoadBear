using Microsoft.EntityFrameworkCore;

namespace LoadBear.Api.Data;

public class LoadBearDbContext : DbContext
{
    public LoadBearDbContext(DbContextOptions<LoadBearDbContext> options) : base(options)
    {
    }

    // DbSet<TEntity> properties (Users, Teams, KnowledgeItems) are added once
    // the corresponding entities are modeled — see Section 7 of the PRD.

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
