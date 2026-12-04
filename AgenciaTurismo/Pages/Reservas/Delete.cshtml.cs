// Exercício: 11 e 12
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public DeleteModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public Reserva Reserva { get; set; } = null!;

    public string Destinos { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico!)
                .ThenInclude(p => p.Destinos)
                    .ThenInclude(d => d.PaisDestino)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reserva == null)
        {
            return NotFound();
        }

        Reserva = reserva;

        if (reserva.PacoteTuristico != null)
        {
            Destinos = string.Join(", ", reserva.PacoteTuristico.Destinos.Select(d => $"{d.Nome} - {d.PaisDestino?.Nome}"));
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas.FindAsync(id);

        if (reserva == null)
        {
            return NotFound();
        }

        reserva.IsDeleted = true;
        reserva.DeletedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        SistemaLog.Gravar($"Reserva {reserva.Id} cancelada (exclusão lógica).");

        TempData["Mensagem"] = "Reserva cancelada.";
        return RedirectToPage("./Index");
    }
}
