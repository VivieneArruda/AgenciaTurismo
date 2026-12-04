// Exercício: 3
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class CalcularTotalModel : PageModel
{
    private readonly Func<int, int, decimal> calcularValorTotal = (dias, diaria) => dias * diaria;

    [BindProperty]
    [Display(Name = "Quantidade de dias do pacote")]
    [Range(1, 60, ErrorMessage = "Informe de 1 a 60 dias.")]
    public int Dias { get; set; }

    [BindProperty]
    [Display(Name = "Valor da diária")]
    [Range(1, 100000, ErrorMessage = "Informe uma diária entre 1 e 100000.")]
    public int Diaria { get; set; }

    public decimal? ValorTotal { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        ValorTotal = calcularValorTotal(Dias, Diaria);

        return Page();
    }
}
