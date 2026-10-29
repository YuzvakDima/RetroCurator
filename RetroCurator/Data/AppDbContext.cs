using Microsoft.EntityFrameworkCore;
using RetroCurator.Models;
using System.Reflection.Emit;

namespace RetroCurator.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=collection.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>()
                .HasIndex(g => g.RomPath)
                .IsUnique();
        }
    }
}