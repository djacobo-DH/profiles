using Microsoft.EntityFrameworkCore;

namespace profilesAspire.ApiService.Models
{
public class TodoContext : DbContext
{
    public TodoContext(DbContextOptions<TodoContext> options)
         : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>()
            .ToTable("profileUsers", t => t.ExcludeFromMigrations());

            modelBuilder.Entity<TodoItem>().ToTable("ProfilesTodoItems");

            base.OnModelCreating(modelBuilder);
    }
}

}
