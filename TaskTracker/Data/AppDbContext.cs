using Microsoft.EntityFrameworkCore;
using TaskTracker.Models;

namespace TaskTracker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Tag> Tags { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>().Property(t => t.Title).HasMaxLength(200);
            modelBuilder.Entity<Tag>().Property(t => t.Name).HasMaxLength(50);

            // Защита от дублей тегов на уровне БД
            modelBuilder.Entity<Tag>().HasIndex(t => t.Name).IsUnique();

            // many-to-many для Tags и Tasks
            modelBuilder.Entity<TaskItem>().HasMany(t => t.Tags).WithMany(g => g.Tasks);
        }
    }
}
