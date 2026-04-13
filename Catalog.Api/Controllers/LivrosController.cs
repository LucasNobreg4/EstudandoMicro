using Catalog.Api.DTOs;
using Catalog.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivrosController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    /// <summary>
    /// Obter todos os livros
    /// </summary>
    [HttpGet]
    [ProducesResponseType(statusCode: 200, type: typeof(List<LivroDto>))]
    public async Task<ActionResult<List<LivroDto>>> GetTodos()
    {
        var livros = await _livroService.ObterTodosAsync();
        return Ok(livros);
    }

    /// <summary>
    /// Obter um livro por ID
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(statusCode: 200, type: typeof(LivroDto))]
    [ProducesResponseType(statusCode: 404, type: typeof(ProblemDetails))]
    public async Task<ActionResult<LivroDto>> GetPorId(int id)
    {
        var livro = await _livroService.ObterPorIdAsync(id);
        if (livro == null)
            return NotFound(new ProblemDetails
            {
                Status = 404,
                Title = "Livro nÃ£o encontrado",
                Detail = $"Nenhum livro encontrado com o ID {id}"
            });

        return Ok(livro);
    }

    /// <summary>
    /// Criar um novo livro
    /// </summary>
    [HttpPost]
    [ProducesResponseType(statusCode: 201, type: typeof(LivroDto))]
    [ProducesResponseType(statusCode: 400, type: typeof(ProblemDetails))]
    public async Task<ActionResult<LivroDto>> Criar([FromBody] CriarLivroDto dto)
    {
        try
        {
            var livro = await _livroService.CriarAsync(dto);
            return CreatedAtAction(nameof(GetPorId), new { id = livro.Id }, livro);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "OperaÃ§Ã£o invÃ¡lida",
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Atualizar um livro existente
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(statusCode: 200, type: typeof(LivroDto))]
    [ProducesResponseType(statusCode: 404, type: typeof(ProblemDetails))]
    [ProducesResponseType(statusCode: 400, type: typeof(ProblemDetails))]
    public async Task<ActionResult<LivroDto>> Atualizar(int id, [FromBody] CriarLivroDto dto)
    {
        try
        {
            var livro = await _livroService.AtualizarAsync(id, dto);
            if (livro == null)
                return NotFound(new ProblemDetails
                {
                    Status = 404,
                    Title = "Livro nÃ£o encontrado",
                    Detail = $"Nenhum livro encontrado com o ID {id}"
                });

            return Ok(livro);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Status = 400,
                Title = "OperaÃ§Ã£o invÃ¡lida",
                Detail = ex.Message
            });
        }
    }

    /// <summary>
    /// Deletar um livro pelo ID
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(statusCode: 204)]
    [ProducesResponseType(statusCode: 404, type: typeof(ProblemDetails))]
    public async Task<IActionResult> Deletar(int id)
    {
        var deletado = await _livroService.DeletarAsync(id);
        if (!deletado)
            return NotFound(new ProblemDetails
            {
                Status = 404,
                Title = "Livro nÃ£o encontrado",
                Detail = $"Nenhum livro encontrado com o ID {id}"
            });

        return NoContent();
    }
}
