// Exercício: 1
using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Delegates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class CalcularDescontoModel : PageModel
{
    [BindProperty]
    [Display(Name = "Preço da diária")]
    [Range(0.01, 100000, ErrorMessage = "Informe um preço entre 0.01 e 100000.")]
    public decimal Preco { get; set; }

    public decimal ValorDesconto { get; set; }

    public decimal PrecoFinal { get; set; }

    public bool Calculado { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        CalculateDelegate calcular = CalculoDesconto.AplicarDezPorCento;

        PrecoFinal = calcular(Preco);
        ValorDesconto = Preco - PrecoFinal;
        Calculado = true;

        return Page();
    }
}
