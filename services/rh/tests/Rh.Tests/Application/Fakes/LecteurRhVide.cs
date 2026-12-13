using Rh.Application.Abstractions;
using Rh.Application.Personnel.Queries.ListePersonnel;
using Rh.Application.Temps.Queries.MesHeures;

namespace Rh.Tests.Application.Fakes;

/// <summary>Lectures SQL testées sur SQL Server (Infrastructure) ; ici, rien à lire.</summary>
public sealed class LecteurRhVide : ILecteurRh
{
    public Task<IReadOnlyList<EmployeDto>> PersonnelAsync(bool actifsSeulement, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<EmployeDto>>([]);

    public Task<HeuresDuMoisDto?> HeuresAsync(Guid employe, int annee, int mois, CancellationToken cancellationToken) => Task.FromResult<HeuresDuMoisDto?>(null);
}
