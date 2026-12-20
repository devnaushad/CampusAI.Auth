using CampusAI.Auth.Domain;
using Microsoft.EntityFrameworkCore;

namespace CampusAI.Auth.Infrastructure;

public sealed class CampusIdentityDbContext : DbContext
{
    public CampusIdentityDbContext(DbContextOptions<CampusIdentityDbContext> options) : base(options)
    {
        ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;
    }

   
    public DbSet<StudentDetails> StudentDetails => Set<StudentDetails>();
    public DbSet<StudentLogin> StudentLogins => Set<StudentLogin>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CampusIdentityDbContext).Assembly);

    }
}
