// Exercício: 1
namespace AgenciaTurismo.Delegates;

public delegate decimal CalculateDelegate(decimal preco);

public static class CalculoDesconto
{
    public static decimal AplicarDezPorCento(decimal preco)
    {
        return Math.Round(preco * 0.90m, 2);
    }
}
