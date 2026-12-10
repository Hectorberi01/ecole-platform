using Finance.Domain.Caisse;
using Finance.Domain.Encaissement;

namespace Finance.Application.Abstractions;

/// <summary>Séquence de reçus par poste et par année, sans trou.</summary>
public interface IGenerateurNumeroRecu
{
    Task<NumeroRecu> ProchainAsync(PosteCaisse poste, int annee, CancellationToken cancellationToken);
}
