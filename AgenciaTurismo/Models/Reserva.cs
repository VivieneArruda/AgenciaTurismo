// Exercício: 4, 10 e 12
using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public delegate void CapacityReachedHandler(string mensagem);

public class Reserva
{
    public static event CapacityReachedHandler? CapacityReached;

    public int Id { get; set; }

    [Display(Name = "Cliente")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o cliente.")]
    public int ClienteId { get; set; }

    public Cliente? Cliente { get; set; }

    [Display(Name = "Pacote")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o pacote.")]
    public int PacoteTuristicoId { get; set; }

    public PacoteTuristico? PacoteTuristico { get; set; }

    [Display(Name = "Data da reserva")]
    public DateTime DataReserva { get; set; }

    [Display(Name = "Data da viagem")]
    [DataType(DataType.Date)]
    public DateTime DataViagem { get; set; }

    [Display(Name = "Responsável pela viagem")]
    [Required(ErrorMessage = "Informe o nome do responsável.")]
    [MinLength(3, ErrorMessage = "O nome do responsável precisa ter pelo menos 3 caracteres.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string NomeResponsavel { get; set; } = string.Empty;

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public static void VerificarCapacidade(PacoteTuristico pacote, int totalReservas)
    {
        if (totalReservas >= pacote.CapacidadeMaxima)
        {
            CapacityReached?.Invoke($"O pacote {pacote.Titulo} atingiu o limite de {pacote.CapacidadeMaxima} participantes.");
        }
    }
}
