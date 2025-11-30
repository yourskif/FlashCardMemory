using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlashCardMemory.Persistence.Data
{
    public class FlashcardsDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Card> Cards => Set<Card>();

        public FlashcardsDbContext(DbContextOptions<FlashcardsDbContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // SQLite-файл у корені стартового проєкту
                optionsBuilder.UseSqlite("Data Source=flashcards.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(builder =>
            {
                builder.Property(u => u.Name)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.HasMany(u => u.Cards)
                       .WithOne()
                       .HasForeignKey(c => c.UserId)
                       .IsRequired(false);
            });

            modelBuilder.Entity<Card>(builder =>
            {
                builder.Property(c => c.Word)
                       .IsRequired();

                builder.Property(c => c.Definition)
                       .IsRequired();
            });
        }
    }
}
