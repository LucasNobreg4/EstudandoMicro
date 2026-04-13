using Catalog.Api.DTOs;

namespace Catalog.Api.Services;

public interface ILivroService
{
    Task<List<LivroDto>> ObterTodosAsync();
    Task<LivroDto?> ObterPorIdAsync(int id);
    Task<LivroDto> CriarAsync(CriarLivroDto dto);
    Task<LivroDto?> AtualizarAsync(int id, CriarLivroDto dto);
    Task<bool> DeletarAsync(int id);
}
