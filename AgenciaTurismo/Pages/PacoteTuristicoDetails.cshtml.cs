// Exercício: 7
using AgenciaTurismo.Data;
using AgenciaTurismo.Delegates;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class PacoteTuristicoDetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public PacoteTuristicoDetailsModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public PacoteTuristico Pacote { get; set; } = null!;

    public decimal PrecoComDesconto { get; set; }

    public decimal ValorTotal { get; set; }

    public int QuantidadeReservas { get; set; }

    public int VagasRestantes { get; set; }

    public string Situacao { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Destinos)
                .ThenInclude(d => d.PaisDestino)
            .Include(p => p.Reservas)
                .ThenInclude(r => r.Cliente)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (pacote == null)
        {
            return NotFound();
        }

        Pacote = pacote;

        CalculateDelegate calcular = CalculoDesconto.AplicarDezPorCento;
        PrecoComDesconto = calcular(pacote.Preco);

        ValorTotal = pacote.Preco * pacote.DuracaoDias;
        QuantidadeReservas = pacote.Reservas.Count;
        VagasRestantes = Math.Max(pacote.CapacidadeMaxima - QuantidadeReservas, 0);

        if (pacote.DataInicio.Date <= DateTime.Today)
        {
            Situacao = "Encerrado";
        }
        else if (VagasRestantes == 0)
        {
            Situacao = "Esgotado";
        }
        else
        {
            Situacao = "Disponível";
        }

        return Page();
    }
}
