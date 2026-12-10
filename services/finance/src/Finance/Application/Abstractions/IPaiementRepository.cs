using Finance.Domain.Encaissement;

namespace Finance.Application.Abstractions;

public interface IPaiementRepository
{
    void Add(Paiement paiement);

    Task<Paiement?> GetAsync(PaiementId id, CancellationToken cancellationToken);

    Task<Paiement?> ParNumeroRecuAsync(string numero, CancellationToken cancellationToken);

    /// <summary>Paiements Mobile Money initiés avant cet instant et toujours en attente de confirmation.</summary>
    Task<IReadOnlyList<Paiement>> MobileMoneyEnAttenteAsync(DateTimeOffset initiesAvant, CancellationToken cancellationToken);
}
