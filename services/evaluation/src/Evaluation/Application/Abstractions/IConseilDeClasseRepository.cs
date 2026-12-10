using ConseilClasse = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;

namespace Evaluation.Application.Abstractions;

public interface IConseilDeClasseRepository
{
    void Add(ConseilClasse conseil);

    Task<ConseilClasse?> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken);
}
