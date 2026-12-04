// Exercício: 8
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

public class ViewNotesModel : PageModel
{
    private readonly string _pasta;

    public ViewNotesModel(IWebHostEnvironment ambiente)
    {
        _pasta = Path.Combine(ambiente.WebRootPath, "files");
        Directory.CreateDirectory(_pasta);
    }

    [BindProperty]
    [Display(Name = "Título da anotação")]
    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "O título precisa ter entre 3 e 50 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [BindProperty]
    [Display(Name = "Texto")]
    [Required(ErrorMessage = "Escreva o texto da anotação.")]
    [MinLength(3, ErrorMessage = "O texto precisa ter pelo menos 3 caracteres.")]
    public string Texto { get; set; } = string.Empty;

    public List<string> Arquivos { get; set; } = new();

    public string? ArquivoSelecionado { get; set; }

    public string? Conteudo { get; set; }

    public void OnGet(string? arquivo)
    {
        CarregarArquivos();

        if (string.IsNullOrEmpty(arquivo))
        {
            return;
        }

        var nome = Path.GetFileName(arquivo);
        var caminho = Path.Combine(_pasta, nome);

        if (nome.EndsWith(".txt") && System.IO.File.Exists(caminho))
        {
            ArquivoSelecionado = nome;
            Conteudo = System.IO.File.ReadAllText(caminho);
        }
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            CarregarArquivos();
            return Page();
        }

        var nomeLimpo = new string(Titulo.Replace(' ', '-')
            .Where(c => char.IsLetterOrDigit(c) || c == '-')
            .ToArray());

        if (string.IsNullOrEmpty(nomeLimpo))
        {
            nomeLimpo = "nota";
        }

        var nomeArquivo = $"{nomeLimpo}-{DateTime.Now:yyyyMMddHHmmss}.txt";
        System.IO.File.WriteAllText(Path.Combine(_pasta, nomeArquivo), Texto);

        return RedirectToPage(new { arquivo = nomeArquivo });
    }

    private void CarregarArquivos()
    {
        Arquivos = Directory.GetFiles(_pasta, "*.txt")
            .Select(Path.GetFileName)
            .Where(n => n != null)
            .Select(n => n!)
            .OrderBy(n => n)
            .ToList();
    }
}
