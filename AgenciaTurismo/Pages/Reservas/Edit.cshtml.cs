// Exercício: 11 e 12
using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public EditModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public Reserva Reserva { get; set; } = null!;

    [BindProperty]
    public int Id { get; set; }

    [BindProperty]
    [Display(Name = "Responsável pela viagem")]
    [Required(ErrorMessage = "Informe o nome do responsável.")]
    [MinLength(3, ErrorMessage = "O nome do responsável precisa ter pelo menos 3 caracteres.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string NomeResponsavel { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await BuscarAsync(id.Value);

        if (reserva == null)
        {
            return NotFound();
        }

        Reserva = reserva;
        Id = reserva.Id;
        NomeResponsavel = reserva.NomeResponsavel;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var reserva = await BuscarAsync(Id);

        if (reserva == null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            Reserva = reserva;
            return Page();
        }

        reserva.NomeResponsavel = NomeResponsavel;
        await _context.SaveChangesAsync();

        SistemaLog.Gravar($"Reserva {reserva.Id} alterada.");

        TempData["Mensagem"] = "Reserva alterada com sucesso.";
        return RedirectToPage("./Index");
    }

    private async Task<Reserva?> BuscarAsync(int id)
    {
        return await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
}
