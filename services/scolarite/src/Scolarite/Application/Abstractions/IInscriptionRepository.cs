using Scolarite.Domain.Eleves;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Application.Abstractions;

public interface IInscriptionRepository
{
    void Add(Inscription inscription);

    Task<Inscription?> GetAsync(InscriptionId id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Inscription>> DeLEleveAsync(EleveId eleve, CancellationToken cancellationToken);

    /// <summary>Inscriptions demandées ou validées dans la classe.</summary>
    Task<int> EffectifEnCoursAsync(ClasseId classe, CancellationToken cancellationToken);

    /// <summary>Élèves dont une inscription de l'année a été validée, hors départ par transfert.</summary>
    Task<IReadOnlyList<EleveId>> ElevesFacturablesAsync(AnneeScolaireId annee, CancellationToken cancellationToken);

    /// <summary>Élèves dont une inscription de l'année est partie par transfert.</summary>
    Task<IReadOnlyList<EleveId>> ElevesTransferesAsync(AnneeScolaireId annee, CancellationToken cancellationToken);
}
