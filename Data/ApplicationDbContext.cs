using Microsoft.EntityFrameworkCore;
using TodoApp.Models;

namespace TodoApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TodoTask> Tasks { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Map the entity to the "Tasks" table
            modelBuilder.Entity<TodoTask>(entity =>
            {
                entity.ToTable("Tasks");
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Description).IsRequired(false);
                entity.Property(t => t.DueDate).IsRequired();
                entity.Property(t => t.IsCompleted).HasDefaultValue(false);
                entity.Property(t => t.UserId).IsRequired();
            });
        }
    }
}
