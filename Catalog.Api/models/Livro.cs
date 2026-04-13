using System.ComponentModel.DataAnnotations;

namespace Catalog.Api.Models;

public class Livro
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "TÃ­tulo Ã© obrigatÃ³rio")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "TÃ­tulo deve ter entre 3 e 200 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Autor Ã© obrigatÃ³rio")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Autor deve ter entre 3 e 150 caracteres")]
    public string Autor { get; set; } = string.Empty;

    [StringLength(20)]
    public string? ISBN { get; set; }

    [Range(1000, 2100, ErrorMessage = "Ano de publicaÃ§Ã£o deve estar entre 1000 e 2100")]
    public int AnoPublicacao { get; set; }

    [StringLength(500)]
    public string? Descricao { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;
}
