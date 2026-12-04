// Exercício: 10
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class CidadeDestino
{
    public int Id { get; set; }

    [Display(Name = "Cidade")]
    [Required(ErrorMessage = "Informe o nome da cidade.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "A cidade precisa ter entre 2 e 60 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "País")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o país.")]
    public int PaisDestinoId { get; set; }

    public PaisDestino? PaisDestino { get; set; }

    public List<PacoteTuristico> Pacotes { get; set; } = new();
}