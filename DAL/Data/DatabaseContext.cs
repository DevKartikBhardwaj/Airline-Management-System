
using DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Shared.Enums;

namespace DAL.Data
{
    public class DatabaseContext:DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=localhost\\MSSQLSERVER01;Initial Catalog=KartikDb1;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                //seeding admin data
                entity.HasData(
                    new User() { Id = new Guid("e66af686-495a-4d70-8138-b540601070ad"), Name = "Kartik Bhardwaj", Email = "Kartik@gmail.com", Password = "Kartik123@", Role = Role.Admin }
                    );

                entity
                    .HasMany(u => u.Bookings)
                    .WithOne(b => b.User)
                    .HasForeignKey(b=>b.UserId);

                entity.Property(e => e.Id)
                    .HasColumnName("UserId");

                entity.Property(e => e.Email).IsRequired();
                entity.Property(e => e.Password).IsRequired();
                entity.Property(e => e.Role)
                    .HasConversion<int>();
            });

            modelBuilder.Entity<Booking>(entity =>
            {
               
                entity.Property(e => e.Id)
                    .HasColumnName("BookingId");

                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.FlightId).IsRequired();

                entity.Property(e => e.Status)
                    .HasConversion<int>();


            });

            modelBuilder.Entity<Flight>(entity =>
            {
                entity
                    .HasMany(f => f.Bookings)
                    .WithOne(b => b.Flight)
                    .HasForeignKey(b => b.FlightId);
                
                entity.Property(e => e.Id).HasColumnName("FlightId");
                    
            });
        }
    }
}
