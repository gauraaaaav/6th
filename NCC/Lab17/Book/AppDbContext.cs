using Lab17.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab17.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Price = 3500m, PublishedYear = 2008 },
                new Book { Id = 2, Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Price = 2800m, PublishedYear = 1999 }
            );
        }
    }
}