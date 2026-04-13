using Catalog.Api.Data;
using Catalog.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly LivrosContext _context;

    public LivroRepository(LivrosContext context)
    {
        _context = context;
    }

    public async Task<List<Livro>> GetAllAsync()
    {
        return await _context.Livros.OrderBy(l => l.Titulo).ToListAsync();
    }

    public async Task<Livro?> GetByIdAsync(int id)
    {
        return await _context.Livros.FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<bool> ExisteISBNAsync(string isbn, int? idExcluir = null)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            return false;

        return await _context.Livros
            .AnyAsync(l => l.ISBN == isbn && (idExcluir == null || l.Id != idExcluir));
    }

    public async Task AddAsync(Livro livro)
    {
        await _context.Livros.AddAsync(livro);
    }

    public void Update(Livro livro)
    {
        livro.DataAtualizacao = DateTime.UtcNow;
        _context.Livros.Update(livro);
    }

    public void Delete(Livro livro)
    {
        _context.Livros.Remove(livro);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
