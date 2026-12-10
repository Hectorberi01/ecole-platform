using Finance.Application.Abstractions;
using Finance.Domain.Caisse;
using Finance.Domain.Encaissement;

namespace Finance.Tests.Application.Fakes;

public sealed class NumerosEnMemoire : IGenerateurNumeroRecu
{
    private readonly Dictionary<(string, int), int> _sequences = [];

    public Task<NumeroRecu> ProchainAsync(PosteCaisse poste, int annee, CancellationToken cancellationToken)
    {
        var suivant = _sequences.GetValueOrDefault((poste.Code, annee)) + 1;
        _sequences[(poste.Code, annee)] = suivant;
        return Task.FromResult(NumeroRecu.Generer(poste, annee, suivant));
    }
}
