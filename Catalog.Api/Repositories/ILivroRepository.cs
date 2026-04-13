using Catalog.Api.Models;

namespace Catalog.Api.Repositories;

public interface ILivroRepository
{
    Task<List<Livro>> GetAllAsync();
    Task<Livro?> GetByIdAsync(int id);
    Task<bool> ExisteISBNAsync(string isbn, int? idExcluir = null);
    Task AddAsync(Livro livro);
    void Update(Livro livro);
    void Delete(Livro livro);
    Task SaveChangesAsync();
}
