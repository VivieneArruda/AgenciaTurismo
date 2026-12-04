// Exercício: 2
namespace AgenciaTurismo.Services;

public static class SistemaLog
{
    public static List<string> Memoria = new();

    public static Action<string>? Registrar;

    static SistemaLog()
    {
        Registrar = LogToConsole;
        Registrar += LogToFile;
        Registrar += LogToMemory;
    }

    public static void LogToConsole(string mensagem)
    {
        Console.WriteLine(mensagem);
    }

    public static void LogToFile(string mensagem)
    {
        var caminho = Path.Combine(Directory.GetCurrentDirectory(), "log.txt");
        File.AppendAllText(caminho, mensagem + Environment.NewLine);
    }

    public static void LogToMemory(string mensagem)
    {
        Memoria.Add(mensagem);
    }

    public static void Gravar(string mensagem)
    {
        Registrar?.Invoke($"{DateTime.Now:dd/MM/yyyy HH:mm:ss} - {mensagem}");
    }
}
