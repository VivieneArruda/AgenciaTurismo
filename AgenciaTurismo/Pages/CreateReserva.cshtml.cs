// Exercício: 5 e 12
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

[Authorize]
public class CreateReservaModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    private readonly ReservaService _reservaService;

    public CreateReservaModel(AgenciaTurismoContext context, ReservaService reservaService)
    {
        _context = context;
        _reservaService = reservaService;
    }

    [BindProperty]
    public Reserva Reserva { get; set; } = new();

    public SelectList Clientes { get; set; } = null!;

    public SelectList Pacotes { get; set; } = null!;

    public async Task OnGetAsync()
    {
        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        var erro = await _reservaService.CriarAsync(Reserva);

        if (erro != null)
        {
            ModelState.AddModelError(string.Empty, erro);
            await CarregarListasAsync();
            return Page();
        }

        TempData["Mensagem"] = "Reserva cadastrada com sucesso.";
        return RedirectToPage("/Index");
    }

    private async Task CarregarListasAsync()
    {
        var hoje = DateTime.Today;

        var clientes = await _context.Clientes
            .OrderBy(c => c.Nome)
            .ToListAsync();

        var pacotes = await _context.PacotesTuristicos
            .Where(p => p.DataInicio > hoje)
            .OrderBy(p => p.DataInicio)
            .ToListAsync();

        Clientes = new SelectList(clientes, "Id", "Nome");
        Pacotes = new SelectList(
            pacotes.Select(p => new { p.Id, Texto = $"{p.Titulo} - {p.DataInicio:dd/MM/yyyy}" }),
            "Id",
            "Texto");
    }
}
