using BuildingBlocks.Domain;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Eleves;

namespace Scolarite.Tests.Application.Fakes;

public sealed class MatriculesEnMemoire : IMatriculeGenerator
{
    private readonly Dictionary<(EcoleId, int), int> _sequences = [];

    public Task<Matricule> NextAsync(EcoleId ecole, int annee, CancellationToken cancellationToken)
    {
        var suivant = _sequences.GetValueOrDefault((ecole, annee)) + 1;
        _sequences[(ecole, annee)] = suivant;
        return Task.FromResult(Matricule.Generer(annee, suivant));
    }
}
