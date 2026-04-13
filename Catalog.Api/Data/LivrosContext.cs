using Catalog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Data;

public class LivrosContext : DbContext
{
    public LivrosContext(DbContextOptions<LivrosContext> options) : base(options)
    {
    }

    public DbSet<Livro> Livros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ConfiguraÃ§Ãµes de Ã­ndices
        modelBuilder.Entity<Livro>()
            .HasIndex(l => l.ISBN)
            .IsUnique()
            .HasFilter("[ISBN] IS NOT NULL");

        // ConfiguraÃ§Ã£o de colunas
        modelBuilder.Entity<Livro>()
            .Property(l => l.Titulo)
            .IsRequired()
            .HasMaxLength(200);

        modelBuilder.Entity<Livro>()
            .Property(l => l.Autor)
            .IsRequired()
            .HasMaxLength(150);
    }
}
