using VieScolaire.Application.Abstractions;
using VieScolaire.Application.CahierDeTextes.Queries.DevoirsAFaire;
using VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;
using VieScolaire.Application.Presences.Queries.AbsentsDuJour;

namespace VieScolaire.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurVieScolaireVide : ILecteurVieScolaire
{
    public Task<EmploiDuTempsDto?> EmploiDuTempsAsync(Guid classe, CancellationToken cancellationToken) => Task.FromResult<EmploiDuTempsDto?>(null);

    public Task<IReadOnlyList<AbsentDto>> AbsentsAsync(DateOnly jour, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<AbsentDto>>([]);

    public Task<IReadOnlyList<DevoirDto>> DevoirsAsync(Guid classe, DateOnly aPartirDu, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<DevoirDto>>([]);
}
