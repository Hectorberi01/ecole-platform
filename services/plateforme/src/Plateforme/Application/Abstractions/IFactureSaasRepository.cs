using Plateforme.Domain.FacturationSaas;

namespace Plateforme.Application.Abstractions;

public interface IFactureSaasRepository
{
    void Add(FactureSaas facture);

    Task<FactureSaas?> GetAsync(FactureSaasId id, CancellationToken cancellationToken);

    /// <summary>Prochaine séquence de l'année, sans trou (verrou ou séquence SQL).</summary>
    Task<int> ProchaineSequenceAsync(int annee, CancellationToken cancellationToken);

    /// <summary>Factures émises dont l'échéance est antérieure à cette date.</summary>
    Task<IReadOnlyList<FactureSaas>> EchuesAsync(DateOnly date, CancellationToken cancellationToken);
}
