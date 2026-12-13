using Rh.Application.Affectations.Queries.ListeAffectations;
using Rh.Application.Paie.Queries.PeriodesPaie;
using Rh.Application.Personnel.Queries.DossiersPersonnel;
using Rh.Application.Personnel.Queries.ListePersonnel;
using Rh.Application.Temps.Queries.FeuillesHeures;
using Rh.Application.Temps.Queries.ListeConges;
using Rh.Application.Temps.Queries.MesHeures;

namespace Rh.Application.Abstractions;

/// <summary>Modèles de lecture de l'école courante (SQL ; EF quand des montants chiffrés sont lus).</summary>
public interface ILecteurRh
{
    Task<IReadOnlyList<EmployeDto>> PersonnelAsync(bool actifsSeulement, CancellationToken cancellationToken);

    Task<HeuresDuMoisDto?> HeuresAsync(Guid employe, int annee, int mois, CancellationToken cancellationToken);

    Task<IReadOnlyList<DossierEmployeDto>> DossiersAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<CongeDto>> CongesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PeriodePaieDto>> PeriodesPaieAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<FeuilleHeuresDto>> FeuillesHeuresAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<AffectationDto>> AffectationsAsync(Guid? annee, CancellationToken cancellationToken);
}
