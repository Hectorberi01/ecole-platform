using Rh.Application.Abstractions;
using Rh.Application.Affectations.Queries.ListeAffectations;
using Rh.Application.Paie.Queries.PeriodesPaie;
using Rh.Application.Personnel.Queries.DossiersPersonnel;
using Rh.Application.Personnel.Queries.ListePersonnel;
using Rh.Application.Temps.Queries.FeuillesHeures;
using Rh.Application.Temps.Queries.ListeConges;
using Rh.Application.Temps.Queries.MesHeures;

namespace Rh.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurRhVide : ILecteurRh
{
    public Task<IReadOnlyList<EmployeDto>> PersonnelAsync(bool actifsSeulement, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EmployeDto>>([]);

    public Task<HeuresDuMoisDto?> HeuresAsync(Guid employe, int annee, int mois, CancellationToken cancellationToken) => Task.FromResult<HeuresDuMoisDto?>(null);

    public Task<IReadOnlyList<DossierEmployeDto>> DossiersAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<DossierEmployeDto>>([]);

    public Task<IReadOnlyList<CongeDto>> CongesAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<CongeDto>>([]);

    public Task<IReadOnlyList<PeriodePaieDto>> PeriodesPaieAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<PeriodePaieDto>>([]);

    public Task<IReadOnlyList<FeuilleHeuresDto>> FeuillesHeuresAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<FeuilleHeuresDto>>([]);

    public Task<IReadOnlyList<AffectationDto>> AffectationsAsync(Guid? annee, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<AffectationDto>>([]);
}
