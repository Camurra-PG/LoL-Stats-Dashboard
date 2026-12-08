using LolStats.Models;
using Microsoft.EntityFrameworkCore;

namespace LolStats.Data;

public class LolStatsDbContext : DbContext
{
    public LolStatsDbContext(DbContextOptions<LolStatsDbContext> options) : base(options)
    {
    }

    public DbSet<Match> Matches => Set<Match>();
    public DbSet<Participant> Participants => Set<Participant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Match>(entity =>
            entity.Property(m => m.MatchId).HasMaxLength(30).IsRequired());
    }
}