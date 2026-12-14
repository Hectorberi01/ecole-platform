using Finance.Domain.Encaissement;

namespace Finance.Application.Abstractions;

/// <summary>Réglages Mobile Money de l'école courante, un par opérateur réglé.</summary>
public interface IMoyenPaiementRepository
{
    void Add(MoyenPaiement moyen);

    Task<IReadOnlyList<MoyenPaiement>> DeLEcoleAsync(CancellationToken cancellationToken);
}
