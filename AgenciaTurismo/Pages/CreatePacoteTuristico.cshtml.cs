// Exercício: 5 e 12
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

[Authorize]
public class CreatePacoteTuristicoModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreatePacoteTuristicoModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PacoteTuristico Pacote { get; set; } = new();

    [BindProperty]
    public List<int> DestinosSelecionados { get; set; } = new();

    public List<CidadeDestino> Cidades { get; set; } = new();

    public async Task OnGetAsync()
    {
        Pacote.DataInicio = DateTime.Today.AddDays(30);
        await CarregarCidadesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (DestinosSelecionados.Count == 0)
        {
            ModelState.AddModelError("DestinosSelecionados", "Escolha pelo menos um destino.");
        }

        if (Pacote.DataInicio.Date <= DateTime.Today)
        {
            ModelState.AddModelError("Pacote.DataInicio", "A data de início precisa ser futura.");
        }

        if (!ModelState.IsValid)
        {
            await CarregarCidadesAsync();
            return Page();
        }

        Pacote.Destinos = await _context.CidadesDestino
            .Where(c => DestinosSelecionados.Contains(c.Id))
            .ToListAsync();

        _context.PacotesTuristicos.Add(Pacote);
        await _context.SaveChangesAsync();

        SistemaLog.Gravar($"Pacote {Pacote.Titulo} cadastrado.");

        TempData["Mensagem"] = "Pacote cadastrado com sucesso.";
        return RedirectToPage("/Index");
    }

    private async Task CarregarCidadesAsync()
    {
        Cidades = await _context.CidadesDestino
            .Include(c => c.PaisDestino)
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }
}
