using football_data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace football_data.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<League> Leagues => Set<League>();
    public DbSet<LeagueSeasonSync> LeagueSeasonSyncs => Set<LeagueSeasonSync>();
    public DbSet<Standing> Standings => Set<Standing>();
    public DbSet<Fixture> Fixtures => Set<Fixture>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<League>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ApiLeagueId).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Type).HasMaxLength(100);
            entity.Property(x => x.CountryName).HasMaxLength(200);
            entity.Property(x => x.CountryCode).HasMaxLength(32);
        });

        modelBuilder.Entity<LeagueSeasonSync>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.LeagueId, x.Season }).IsUnique();
            entity.HasOne(x => x.League)
                .WithMany(x => x.SeasonSyncs)
                .HasForeignKey(x => x.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Standing>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => new { x.LeagueId, x.Season, x.TeamId }).IsUnique();
            entity.Property(x => x.TeamName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.GroupName).HasMaxLength(200);
            entity.Property(x => x.Form).HasMaxLength(64);
            entity.Property(x => x.Status).HasMaxLength(64);
            entity.Property(x => x.Description).HasMaxLength(256);
            entity.HasOne(x => x.League)
                .WithMany(x => x.Standings)
                .HasForeignKey(x => x.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Fixture>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.ApiFixtureId).IsUnique();
            entity.HasIndex(x => new { x.LeagueId, x.Season, x.DateUtc });
            entity.Property(x => x.Round).HasMaxLength(200);
            entity.Property(x => x.Referee).HasMaxLength(200);
            entity.Property(x => x.Timezone).HasMaxLength(64);
            entity.Property(x => x.VenueName).HasMaxLength(200);
            entity.Property(x => x.VenueCity).HasMaxLength(200);
            entity.Property(x => x.StatusLong).HasMaxLength(100);
            entity.Property(x => x.StatusShort).HasMaxLength(16);
            entity.Property(x => x.HomeTeamName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.AwayTeamName).HasMaxLength(200).IsRequired();
            entity.HasOne(x => x.League)
                .WithMany(x => x.Fixtures)
                .HasForeignKey(x => x.LeagueId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
