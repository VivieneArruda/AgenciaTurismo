// Exercício: 2 e 12
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

[Authorize]
public class LogsModel : PageModel
{
    public List<string> Registros { get; set; } = new();

    public void OnGet()
    {
        Registros = Enumerable.Reverse(SistemaLog.Memoria).ToList();
    }
}
