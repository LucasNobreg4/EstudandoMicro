using Catalog.Api.DTOs;
using Catalog.Api.Models;
using Catalog.Api.Repositories;

namespace Catalog.Api.Services;

public class LivroService : ILivroService
{
    private readonly ILivroRepository _repository;

    public LivroService(ILivroRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<LivroDto>> ObterTodosAsync()
    {
        var livros = await _repository.GetAllAsync();
        return livros.Select(MapearParaDto).ToList();
    }

    public async Task<LivroDto?> ObterPorIdAsync(int id)
    {
        var livro = await _repository.GetByIdAsync(id);
        return livro == null ? null : MapearParaDto(livro);
    }

    public async Task<LivroDto> CriarAsync(CriarLivroDto dto)
    {
        // Validar se ISBN jÃ¡ existe
        if (!string.IsNullOrWhiteSpace(dto.ISBN) && await _repository.ExisteISBNAsync(dto.ISBN))
            throw new InvalidOperationException($"JÃ¡ existe um livro com o ISBN '{dto.ISBN}'");

        var livro = new Livro
        {
            Titulo = dto.Titulo.Trim(),
            Autor = dto.Autor.Trim(),
            ISBN = string.IsNullOrWhiteSpace(dto.ISBN) ? null : dto.ISBN.Trim(),
            AnoPublicacao = dto.AnoPublicacao,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim(),
            DataCriacao = DateTime.UtcNow,
            DataAtualizacao = DateTime.UtcNow
        };

        await _repository.AddAsync(livro);
        await _repository.SaveChangesAsync();

        return MapearParaDto(livro);
    }

    public async Task<LivroDto?> AtualizarAsync(int id, CriarLivroDto dto)
    {
        var livro = await _repository.GetByIdAsync(id);
        if (livro == null)
            return null;

        // Validar se ISBN jÃ¡ existe em outro livro
        if (!string.IsNullOrWhiteSpace(dto.ISBN) && 
            await _repository.ExisteISBNAsync(dto.ISBN, id))
            throw new InvalidOperationException($"JÃ¡ existe outro livro com o ISBN '{dto.ISBN}'");

        livro.Titulo = dto.Titulo.Trim();
        livro.Autor = dto.Autor.Trim();
        livro.ISBN = string.IsNullOrWhiteSpace(dto.ISBN) ? null : dto.ISBN.Trim();
        livro.AnoPublicacao = dto.AnoPublicacao;
        livro.Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? null : dto.Descricao.Trim();

        _repository.Update(livro);
        await _repository.SaveChangesAsync();

        return MapearParaDto(livro);
    }

    public async Task<bool> DeletarAsync(int id)
    {
        var livro = await _repository.GetByIdAsync(id);
        if (livro == null)
            return false;

        _repository.Delete(livro);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static LivroDto MapearParaDto(Livro livro)
    {
        return new LivroDto
        {
            Id = livro.Id,
            Titulo = livro.Titulo,
            Autor = livro.Autor,
            ISBN = livro.ISBN,
            AnoPublicacao = livro.AnoPublicacao,
            Descricao = livro.Descricao,
            DataCriacao = livro.DataCriacao,
            DataAtualizacao = livro.DataAtualizacao
        };
    }
}
