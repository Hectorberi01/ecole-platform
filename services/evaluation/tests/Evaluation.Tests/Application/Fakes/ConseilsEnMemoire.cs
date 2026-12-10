using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Conseil = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;
using ConseilId = Evaluation.Domain.ConseilDeClasse.ConseilDeClasseId;

namespace Evaluation.Tests.Application.Fakes;

public sealed class ConseilsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Conseil, ConseilId>(u), IConseilDeClasseRepository
{
    public Task<Conseil?> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        Task.FromResult(Ou(c => c.Classe == classe && c.Periode == periode).SingleOrDefault());
}
