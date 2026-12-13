using BuildingBlocks.Application.Lecture;
using Scolarite.Application.Eleves.Queries.ObtenirFicheEleve;
using Scolarite.Application.Eleves.Queries.RechercherEleves;
using Scolarite.Application.Inscriptions.Queries.ListerInscriptions;
using Scolarite.Application.Referentiel.Queries.ListerAnneesScolaires;
using Scolarite.Application.Referentiel.Queries.ListerClasses;

namespace Scolarite.Application.Abstractions;

/// <summary>Modèles de lecture de l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurScolarite
{
    Task<Page<EleveResumeDto>> RechercherElevesAsync(string? recherche, Guid? classe, Guid? annee, Pagination pagination, CancellationToken cancellationToken);

    Task<FicheEleveDto?> FicheEleveAsync(Guid eleve, CancellationToken cancellationToken);

    Task<IReadOnlyList<ClasseDto>> ClassesAsync(Guid? annee, CancellationToken cancellationToken);

    Task<IReadOnlyList<AnneeScolaireDto>> AnneesScolairesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<InscriptionDto>> InscriptionsAsync(Guid? annee, CancellationToken cancellationToken);
}
