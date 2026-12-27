using Microsoft.EntityFrameworkCore;
using StudyBookingTool.Models;


namespace StudyBookingTool.DAL;


public class StudyDbContext : DbContext
{
    public StudyDbContext(DbContextOptions<StudyDbContext> options) : base(options)
    {

    }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Models.Attribute> Attributes { get; set; }
    public DbSet<Building> Buildings { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<AuthToken> Tokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("room");
            e.Property(r => r.Id).HasColumnName("id");

            // One building to many rooms. A building with rooms cannot be deleted.
            e.HasOne(r => r.Building)
                .WithMany()
                .HasForeignKey(r => r.BuildingId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reservation>(e =>
        {
            e.ToTable("reservation", t =>
            {
                // Requires that the startTime and endTime is right compared to eachother
                t.HasCheckConstraint("CK_reservation_startTime", "startTime < endTime");
                t.HasCheckConstraint("CK_reservation_startTime_range", "startTime >= 0 AND startTime <= 1440");
                t.HasCheckConstraint("CK_reservation_endTime_range", "endTime > 0 AND endTime <= 1440");
                // Cannot be longer than 3 hours (180 minutes)
                t.HasCheckConstraint("CK_reservation_length_max", "endTime - startTime <= 180");
                // Cannot be shorter than half an hour (30 minutes)
                t.HasCheckConstraint("CK_reservation_length_min", "endTime - startTime >= 30");
            });

            e.Property(r => r.Id).HasColumnName("id");
            e.Property(r => r.Mail).HasColumnName("mail");
            e.Property(r => r.RoomId).HasColumnName("roomId");
            e.Property(r => r.Date).HasColumnName("date");
            e.Property(r => r.StartTime).HasColumnName("startTime");
            e.Property(r => r.EndTime).HasColumnName("endTime");

            // One room to many reservations. Deleting a room deletes its reservations.
            e.HasOne(r => r.Room)
                .WithMany(room => room.Reservations)
                .HasForeignKey(r => r.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Building>(e =>
        {
            e.ToTable("building");
            e.Property(b => b.Id).HasColumnName("id");
        });

        modelBuilder.Entity<Models.Attribute>(e =>
        {
            e.ToTable("attribute");
            e.Property(a => a.Id).HasColumnName("id");
            e.HasMany(a => a.Rooms)
                .WithMany(r => r.Attributes);
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("user");
            e.HasKey(u => u.Mail);
        });

        modelBuilder.Entity<AuthToken>(e =>
        {
            e.ToTable("token");
            e.HasKey(t => t.Token);
        });
    }
}
