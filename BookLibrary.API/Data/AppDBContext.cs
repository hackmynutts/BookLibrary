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
                entity.HasKey(b => b.codigo);
                entity.Property(b => b.titulo).HasMaxLength(500).IsRequired();
                entity.Property(b => b.autor).IsRequired();
                entity.Property(b => b.year).IsRequired();
                entity.Property(b => b.producer).HasMaxLength(500);
                entity.Property(b => b.Estado).IsRequired();
            });
        }
    }
}
