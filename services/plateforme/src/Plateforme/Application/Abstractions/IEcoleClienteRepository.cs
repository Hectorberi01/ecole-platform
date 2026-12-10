using BuildingBlocks.Domain;
using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Application.Abstractions;

public interface IEcoleClienteRepository
{
    void Add(EcoleCliente ecole);

    Task<EcoleCliente?> GetAsync(EcoleId id, CancellationToken cancellationToken);

    /// <summary>Écoles en essai dont la fin d'essai est antérieure à cette date.</summary>
    Task<IReadOnlyList<EcoleCliente>> EssaisExpiresAsync(DateOnly date, CancellationToken cancellationToken);
}
