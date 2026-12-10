using Evaluation.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Conseil = Evaluation.Domain.ConseilDeClasse.ConseilDeClasse;

namespace Evaluation.Infrastructure.Persistence.Repositories;

internal sealed class ConseilDeClasseRepository(EvaluationDbContext db) : IConseilDeClasseRepository
{
    public void Add(Conseil conseil) => db.Set<Conseil>().Add(conseil);

    public Task<Conseil?> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken) =>
        db.Set<Conseil>().SingleOrDefaultAsync(c => c.Classe == classe && c.Periode == periode, cancellationToken);
}
