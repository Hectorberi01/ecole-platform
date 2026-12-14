using VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;
using VieScolaire.Application.CahierDeTextes.Queries.ListerCahier;
using VieScolaire.Application.Discipline.Queries.ListerIncidents;
using VieScolaire.Application.Discipline.Queries.ListerSanctions;
using VieScolaire.Application.EmploiDuTemps.Queries.ListerCreneaux;
using VieScolaire.Application.EmploiDuTemps.Queries.ListerSeances;
using VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;
using VieScolaire.Application.Presences.Queries.AbsentsDuJour;
using VieScolaire.Application.Presences.Queries.ListerAbsences;

namespace VieScolaire.Application.Abstractions;

/// <summary>Modèles de lecture de l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurVieScolaire
{
    Task<EmploiDuTempsDto?> EmploiDuTempsAsync(Guid classe, CancellationToken cancellationToken);

    Task<IReadOnlyList<AbsentDto>> AbsentsAsync(DateOnly jour, CancellationToken cancellationToken);

    Task<IReadOnlyList<DevoirDto>> DevoirsAsync(Guid classe, DateOnly aPartirDu, CancellationToken cancellationToken);

    Task<IReadOnlyList<SeanceDto>> SeancesAsync(DateOnly du, DateOnly au, Guid? classe, CancellationToken cancellationToken);

    Task<IReadOnlyList<CreneauClasseDto>> CreneauxAsync(CancellationToken cancellationToken);

    /// <summary>Absences depuis la date (toutes si nulle), de tous les élèves ou d'un seul.</summary>
    Task<IReadOnlyList<AbsenceDto>> AbsencesAsync(DateOnly? depuis, Guid? eleve, CancellationToken cancellationToken);

    Task<IReadOnlyList<IncidentDto>> IncidentsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<SanctionDto>> SanctionsAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<EntreeCahierDto>> CahierAsync(DateOnly du, DateOnly au, CancellationToken cancellationToken);
}
