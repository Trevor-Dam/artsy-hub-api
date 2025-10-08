using Microsoft.EntityFrameworkCore;
using ArtsyHubAPI.Utils;
using MySql.EntityFrameworkCore.Extensions;
using Microsoft.Extensions.Configuration;
using ArtsyHubAPI.Models;

namespace ArtsyHubAPI.Data
{
    public class ProjectDataContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<ArtPiece> ArtPieces { get; set; }
        public DbSet<Exibition> Exhibitions { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Display> Displays { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Eligibility> Eligibility { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>()
                .HasIndex("Email")
                .IsUnique();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL(Secrecy.ConnectionString);
        }
    }
}
