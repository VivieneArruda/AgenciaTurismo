// Exercício: 6
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages;

public class CreateClienteModel : PageModel
{
    private readonly AgenciaTurismoContext _context;

    public CreateClienteModel(AgenciaTurismoContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var emailExiste = await _context.Clientes.AnyAsync(c => c.Email == Cliente.Email);

        if (emailExiste)
        {
            ModelState.AddModelError("Cliente.Email", "Já existe um cliente com esse e-mail.");
            return Page();
        }

        _context.Clientes.Add(Cliente);
        await _context.SaveChangesAsync();

        SistemaLog.Gravar($"Cliente {Cliente.Nome} cadastrado.");

        TempData["Mensagem"] = "Cliente cadastrado com sucesso.";
        return RedirectToPage("/Index");
    }
}
