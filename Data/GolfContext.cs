using LeagueManager.Models;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Data;

public class GolfContext : DbContext
{
    public GolfContext(DbContextOptions<GolfContext> options) : base(options) { }

    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Course>().HasData(
            new Course { Id = 1, Name = "Augusta National Golf Club", Location = "Augusta, Georgia", Par = 72, Designer = "Alister MacKenzie and Bobby Jones", KnownFor = "Home of the Masters" },
            new Course { Id = 2, Name = "Pebble Beach Golf Links", Location = "Pebble Beach, California", Par = 72, Designer = "Jack Neville and Douglas Grant", KnownFor = "Cliffside holes along the Pacific Ocean" },
            new Course { Id = 3, Name = "TPC Sawgrass (Stadium Course)", Location = "Ponte Vedra Beach, Florida", Par = 72, Designer = "Pete Dye", KnownFor = "The Players Championship and the island green 17th" },
            new Course { Id = 4, Name = "Old Course at St Andrews", Location = "St Andrews, Scotland", Par = 72, Designer = "Shaped by nature over centuries", KnownFor = "The Home of Golf and the Open Championship" },
            new Course { Id = 5, Name = "Muirfield Village Golf Club", Location = "Dublin, Ohio", Par = 72, Designer = "Jack Nicklaus", KnownFor = "The Memorial Tournament" },
            new Course { Id = 6, Name = "Pinehurst No. 2", Location = "Pinehurst, North Carolina", Par = 70, Designer = "Donald Ross", KnownFor = "Turtleback greens and U.S. Open history" });

        modelBuilder.Entity<Team>().HasData(
            new Team { Id = 1, Name = "Birdie Bunch", City = "Columbus", Wins = 8, Losses = 2 },
            new Team { Id = 2, Name = "Eagle Eyes", City = "Cincinnati", Wins = 7, Losses = 3 },
            new Team { Id = 3, Name = "Sand Trappers", City = "Dayton", Wins = 4, Losses = 6 });

        modelBuilder.Entity<Player>().HasData(
            new Player { Id = 1, FirstName = "Marcus", LastName = "Hill", Handicap = 8.4m, TeamId = 1 },
            new Player { Id = 2, FirstName = "Ava", LastName = "Turner", Handicap = 12.1m, TeamId = 1 },
            new Player { Id = 3, FirstName = "Jordan", LastName = "Lee", Handicap = 5.6m, TeamId = 2 },
            new Player { Id = 4, FirstName = "Priya", LastName = "Shah", Handicap = 15.2m, TeamId = 2 },
            new Player { Id = 5, FirstName = "Sam", LastName = "Patel", Handicap = 18.3m, TeamId = 3 },
            new Player { Id = 6, FirstName = "Chris", LastName = "Morgan", Handicap = 21.7m, TeamId = 3 });
    }
}
