// Exercício: 2, 4 e 5
using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Services;

public class ReservaService
{
    private readonly AgenciaTurismoContext _context;

    public ReservaService(AgenciaTurismoContext context)
    {
        _context = context;
    }

    public async Task<string?> CriarAsync(Reserva reserva)
    {
        var pacote = await _context.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == reserva.PacoteTuristicoId);

        if (pacote == null)
        {
            return "Pacote não encontrado.";
        }

        if (pacote.DataInicio.Date <= DateTime.Today)
        {
            return "Só é possível reservar pacotes com data futura.";
        }

        var total = pacote.Reservas.Count;

        if (total >= pacote.CapacidadeMaxima)
        {
            Reserva.VerificarCapacidade(pacote, total);
            SistemaLog.Gravar($"Tentativa de reserva bloqueada no pacote {pacote.Titulo}: sem vagas.");
            return "Esse pacote não tem mais vagas.";
        }

        var jaExiste = pacote.Reservas.Any(r =>
            r.ClienteId == reserva.ClienteId &&
            r.DataViagem.Date == pacote.DataInicio.Date);

        if (jaExiste)
        {
            return "Esse cliente já tem reserva para esse pacote nessa data.";
        }

        reserva.DataReserva = DateTime.Now;
        reserva.DataViagem = pacote.DataInicio.Date;

        _context.Reservas.Add(reserva);
        await _context.SaveChangesAsync();

        SistemaLog.Gravar($"Reserva {reserva.Id} criada para o cliente {reserva.ClienteId} no pacote {pacote.Titulo}.");

        Reserva.VerificarCapacidade(pacote, total + 1);

        return null;
    }
}
