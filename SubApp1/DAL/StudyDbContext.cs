using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using StudyBookingTool.Models;


namespace StudyBookingTool.DAL;


public class StudyDbContext : IdentityDbContext
{
     public StudyDbContext(DbContextOptions<StudyDbContext> options) : base(options)
    {
        
    }
    public DbSet<Room> Rooms { get; set; } 
    public DbSet<Reservation> Reservations { get; set; } 
    public DbSet<Models.Attribute> Attributes { get; set; }
    public DbSet<Building> Buildings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLazyLoadingProxies();
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Room> (e => {
            // Assign table columns
            e.ToTable("room");
            e.Property(r => r.RoomId).HasColumnName("id");

            //Configure the relationship between Room and Building 
            e.HasOne(r => r.Building)
            .WithMany()
            .HasForeignKey(r => r.BuildingId);


        });
        modelBuilder.Entity<Reservation> (e =>
        {
            e.ToTable("reservation", t =>
            {
                // Requires that the startTime and endTime is right compared to eachother
                t.HasCheckConstraint("CK_reservation_startTime", "startTime < endTime");
                // This can probably be changed to > 0 AND =< 1440 (if it should be possible to book from one day to another)
                t.HasCheckConstraint("CK_reservation_startTime_range", "startTime >= 0 AND startTime <= 1440");
                // ––||––
                t.HasCheckConstraint("CK_reservation_endTime_range", "endTime > 0 AND endTime <= 1440");
                // Cannot be longer than 3 hours (180 minutes)
                t.HasCheckConstraint("CK_reservation_length_max", "endTime - startTime <= 180");
                // Cannot be shorter than half an hour (30 minutes)
                t.HasCheckConstraint("CK_reservation_length_min", "endTime - startTime >= 30");


            });

            // Assign table columns
            e.Property(r => r.Id).HasColumnName("id");
            e.Property(r => r.RoomId).HasColumnName("roomId"); // May be 
            e.Property(r => r.StartTime).HasColumnName("startTime");
            e.Property(r => r.EndTime).HasColumnName("endTime");
            e.Property(r => r.ReservationDate).HasColumnName("reservationDate");

            // Assign foreignkey, one room to many reservation
            e.HasOne(r => r.Room)
                .WithMany(room => room.Reservations)
                .HasForeignKey(r => r.RoomId);
            
             //Assign foreignkey, one user to many reservation
            e.HasOne(reservation =>reservation.User)
            .WithMany()
            .HasForeignKey(reservation=> reservation.UserId);
        });
           

        modelBuilder.Entity<Building> (e =>
        {
            e.ToTable("building");
            e.Property(r => r.Id).HasColumnName("id"); 
        });
        modelBuilder.Entity<Models.Attribute> (e =>
        {
            e.ToTable("attribute");
            e.Property(a => a.Id).HasColumnName("id");
            e.HasMany(a => a.Rooms)
                .WithMany(r => r.Attributes);
        });
    }
}