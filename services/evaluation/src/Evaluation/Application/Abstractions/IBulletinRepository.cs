using BuildingBlocks.Domain;
using Evaluation.Domain.Bulletins;

namespace Evaluation.Application.Abstractions;

public interface IBulletinRepository
{
    void Add(Bulletin bulletin);

    Task<Bulletin?> GetAsync(BulletinId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Bulletin>> DeLaClasseAsync(Guid classe, Guid periode, CancellationToken cancellationToken);

    Task<Bulletin?> DeLEleveAsync(Guid eleve, Guid periode, CancellationToken cancellationToken);

    /// <summary>Toutes écoles : bulletins publiés d'un élève, pour le dossier de transfert.</summary>
    Task<IReadOnlyList<Bulletin>> PubliesDeAsync(EcoleId ecole, Guid eleve, CancellationToken cancellationToken);
}
