// Exercício: 10
using AgenciaTurismo.Models;

namespace AgenciaTurismo.Data;

public static class DadosIniciais
{
    public static void Popular(AgenciaTurismoContext context)
    {
        if (context.PaisesDestino.Any())
        {
            return;
        }

        var brasil = new PaisDestino { Nome = "Brasil" };
        var portugal = new PaisDestino { Nome = "Portugal" };
        var franca = new PaisDestino { Nome = "França" };

        var rio = new CidadeDestino { Nome = "Rio de Janeiro", PaisDestino = brasil };
        var salvador = new CidadeDestino { Nome = "Salvador", PaisDestino = brasil };
        var gramado = new CidadeDestino { Nome = "Gramado", PaisDestino = brasil };
        var lisboa = new CidadeDestino { Nome = "Lisboa", PaisDestino = portugal };
        var porto = new CidadeDestino { Nome = "Porto", PaisDestino = portugal };
        var paris = new CidadeDestino { Nome = "Paris", PaisDestino = franca };

        context.PaisesDestino.AddRange(brasil, portugal, franca);
        context.CidadesDestino.AddRange(rio, salvador, gramado, lisboa, porto, paris);

        context.PacotesTuristicos.AddRange(
            new PacoteTuristico
            {
                Titulo = "Rio e Salvador",
                DataInicio = DateTime.Today.AddDays(40),
                DuracaoDias = 7,
                CapacidadeMaxima = 10,
                Preco = 350m,
                Destinos = new List<CidadeDestino> { rio, salvador }
            },
            new PacoteTuristico
            {
                Titulo = "Portugal Clássico",
                DataInicio = DateTime.Today.AddDays(60),
                DuracaoDias = 10,
                CapacidadeMaxima = 20,
                Preco = 600m,
                Destinos = new List<CidadeDestino> { lisboa, porto }
            },
            new PacoteTuristico
            {
                Titulo = "Paris Express",
                DataInicio = DateTime.Today.AddDays(20),
                DuracaoDias = 5,
                CapacidadeMaxima = 2,
                Preco = 800m,
                Destinos = new List<CidadeDestino> { paris }
            },
            new PacoteTuristico
            {
                Titulo = "Serra Gaúcha",
                DataInicio = DateTime.Today.AddDays(-10),
                DuracaoDias = 4,
                CapacidadeMaxima = 15,
                Preco = 280m,
                Destinos = new List<CidadeDestino> { gramado }
            });

        context.Clientes.AddRange(
            new Cliente { Nome = "Ana Souza", Email = "ana.souza@email.com" },
            new Cliente { Nome = "Carlos Lima", Email = "carlos.lima@email.com" },
            new Cliente { Nome = "Mariana Rocha", Email = "mariana.rocha@email.com" });

        context.SaveChanges();
    }
}