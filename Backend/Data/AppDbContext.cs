using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Goal> Goals { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed básica de categorias (exemplo)
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Salário", Color = "#16a34a" },
                new Category { Id = 2, Name = "Alimentação", Color = "#f59e0b" },
                new Category { Id = 3, Name = "Transporte", Color = "#f59e0b" },
                new Category { Id = 4, Name = "Lazer", Color = "#f59e0b" }
            );
        }
    }
}
