using BookLibrary.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.API.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Book>(entity =>
            { 
                entity.HasKey(b => b.Codigo);
                entity.Property(b => b.Titulo).HasMaxLength(500).IsRequired();
                entity.Property(b => b.Autor).IsRequired();
                entity.Property(b => b.Year).IsRequired();
                entity.Property(b => b.Publisher).HasMaxLength(5000);
                entity.Property(b => b.ImageUrl).HasMaxLength(5000);
                entity.Property(b => b.Estado).IsRequired();
            });
        }
    }
}
