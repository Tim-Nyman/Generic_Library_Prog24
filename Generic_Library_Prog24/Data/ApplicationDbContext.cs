using Generic_Library_Prog24.Models;
using Microsoft.EntityFrameworkCore;

namespace Generic_Library_Prog24.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<LibraryItem> LibraryItems { get; set; } = null!;
        public DbSet<TitleType> TitleTypes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasMany(u => u.LibraryItems)
                .WithOne(li => li.User)
                .HasForeignKey(li => li.UserId)
                .IsRequired();

            modelBuilder.Entity<TitleType>()
                .HasMany(t => t.LibraryItems)
                .WithOne(li => li.TitleType)
                .HasForeignKey(li => li.TitleTypeId)
                .IsRequired();

            modelBuilder.Entity<TitleType>()
                .HasIndex(t => t.Name)
                .IsUnique();

            modelBuilder.Entity<LibraryItem>()
                .Property(li => li.Content)
                .IsRequired()
                .HasMaxLength(250);
        }
    }
}