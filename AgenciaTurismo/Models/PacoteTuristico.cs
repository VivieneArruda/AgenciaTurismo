// Exercício: 10
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título.")]
    [MinLength(3, ErrorMessage = "O título precisa ter pelo menos 3 caracteres.")]
    [StringLength(100, ErrorMessage = "O título pode ter no máximo 100 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Display(Name = "Data de início")]
    [DataType(DataType.Date)]
    public DateTime DataInicio { get; set; }

    [Display(Name = "Duração (dias)")]
    [Range(1, 60, ErrorMessage = "A duração deve ser de 1 a 60 dias.")]
    public int DuracaoDias { get; set; }

    [Display(Name = "Capacidade máxima")]
    [Range(1, 100, ErrorMessage = "A capacidade deve ser de 1 a 100 pessoas.")]
    public int CapacidadeMaxima { get; set; }

    [Display(Name = "Preço da diária")]
    [Range(0.01, 100000, ErrorMessage = "Informe um preço entre 0,01 e 100.000.")]
    public decimal Preco { get; set; }

    public List<CidadeDestino> Destinos { get; set; } = new();

    public List<Reserva> Reservas { get; set; } = new();
}
