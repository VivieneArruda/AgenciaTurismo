// Exercício: 10
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PaisDestino
{
    public int Id { get; set; }

    [Display(Name = "País")]
    [Required(ErrorMessage = "Informe o nome do país.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "O país precisa ter entre 3 e 60 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    public List<CidadeDestino> Cidades { get; set; } = new();
}