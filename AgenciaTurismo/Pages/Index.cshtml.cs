// Exercício: 7
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public IndexModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public List<PacoteTuristico> Pacotes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Pacotes = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .OrderBy(p => p.DataInicio)
            .ToListAsync();
    }

    public int Vagas(PacoteTuristico pacote)
    {
        return Math.Max(pacote.CapacidadeMaxima - pacote.Reservas.Count, 0);
    }

    public string Situacao(PacoteTuristico pacote)
    {
        if (pacote.DataInicio.Date <= DateTime.Today)
        {
            return "Encerrado";
        }

        if (Vagas(pacote) == 0)
        {
            return "Esgotado";
        }

        return "Disponível";
    }
}
