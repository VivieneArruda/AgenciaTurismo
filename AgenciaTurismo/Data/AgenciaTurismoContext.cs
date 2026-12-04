// Exercício: 9, 10 e 12
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data;

public class AgenciaTurismoContext : DbContext
{
    public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options) : base(options)
    {
    }

    public DbSet<PaisDestino> PaisesDestino { get; set; } = null!;
    public DbSet<CidadeDestino> CidadesDestino { get; set; } = null!;
    public DbSet<Cliente> Clientes { get; set; } = null!;
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; } = null!;
    public DbSet<Reserva> Reservas { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CidadeDestino>()
            .HasOne(c => c.PaisDestino)
            .WithMany(p => p.Cidades)
            .HasForeignKey(c => c.PaisDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos)
            .WithMany(c => c.Pacotes)
            .UsingEntity(j => j.ToTable("PacoteDestinos"));

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico)
            .WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reserva>()
            .HasQueryFilter(r => !r.IsDeleted);

        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<PacoteTuristico>()
            .Property(p => p.Preco)
            .HasPrecision(10, 2);
    }
}
