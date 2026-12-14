using VieScolaire.Application.Abstractions;
using VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;
using VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;
using VieScolaire.Application.Discipline.Queries.ListerIncidents;
using VieScolaire.Application.Discipline.Queries.ListerSanctions;
using VieScolaire.Application.EmploiDuTemps.Queries.ListerCreneaux;
using VieScolaire.Application.EmploiDuTemps.Queries.ListerSeances;
using VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;
using VieScolaire.Application.Presences.Queries.AbsentsDuJour;
using VieScolaire.Application.Presences.Queries.ListerAbsences;

namespace VieScolaire.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurVieScolaireVide : ILecteurVieScolaire
{
    public Task<EmploiDuTempsDto?> EmploiDuTempsAsync(Guid classe, CancellationToken cancellationToken) => Task.FromResult<EmploiDuTempsDto?>(null);

    public Task<IReadOnlyList<AbsentDto>> AbsentsAsync(DateOnly jour, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<AbsentDto>>([]);

    public Task<IReadOnlyList<DevoirDto>> DevoirsAsync(Guid classe, DateOnly aPartirDu, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DevoirDto>>([]);

    public Task<IReadOnlyList<SeanceDto>> SeancesAsync(DateOnly du, DateOnly au, Guid? classe, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<SeanceDto>>([]);

    public Task<IReadOnlyList<CreneauClasseDto>> CreneauxAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<CreneauClasseDto>>([]);

    public Task<IReadOnlyList<AbsenceDto>> AbsencesAsync(DateOnly? depuis, Guid? eleve, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<AbsenceDto>>([]);

    public Task<IReadOnlyList<IncidentDto>> IncidentsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<IncidentDto>>([]);

    public Task<IReadOnlyList<SanctionDto>> SanctionsAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<SanctionDto>>([]);

    public Task<IReadOnlyList<EntreeCahierDto>> CahierAsync(DateOnly du, DateOnly au, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EntreeCahierDto>>([]);
}
