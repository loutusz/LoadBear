using LoadBear.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LoadBear.Api.Data;

public class LoadBearDbContext : DbContext
{
    public LoadBearDbContext(DbContextOptions<LoadBearDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<KnowledgeItem> KnowledgeItems => Set<KnowledgeItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LoadBearDbContext).Assembly);

        SeedData.Apply(modelBuilder);
    }
}
