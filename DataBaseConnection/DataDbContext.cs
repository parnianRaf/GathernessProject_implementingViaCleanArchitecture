using GathernessProject_AppCore;
using Microsoft.EntityFrameworkCore;

namespace DataBaseConnection;

public class DataDbContext:DbContext
{
    public virtual DbSet<Member> Members { get; set; }
    public virtual DbSet<Gathering> Gatherings { get; set; }
    public virtual DbSet<Attendee> Attendees { get; set; }
    public virtual DbSet<Invitation> Invitations { get; set; }

    public DataDbContext(DbContextOptions<DataDbContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<BaseClass>(x => x.HasKey(i => i.Id));
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }
}