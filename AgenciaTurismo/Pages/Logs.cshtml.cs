// Exercício: 2
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class LogsModel : PageModel
{
    public List<string> Registros { get; set; } = new();

    public void OnGet()
    {
        Registros = Enumerable.Reverse(SistemaLog.Memoria).ToList();
    }
}
