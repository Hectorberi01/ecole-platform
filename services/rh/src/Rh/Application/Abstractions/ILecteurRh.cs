using Rh.Application.Personnel.Queries.ListePersonnel;
using Rh.Application.Temps.Queries.MesHeures;

namespace Rh.Application.Abstractions;

/// <summary>Modèles de lecture de l'école courante (SQL, sans agrégat).</summary>
public interface ILecteurRh
{
    Task<IReadOnlyList<EmployeDto>> PersonnelAsync(bool actifsSeulement, CancellationToken cancellationToken);

    Task<HeuresDuMoisDto?> HeuresAsync(Guid employe, int annee, int mois, CancellationToken cancellationToken);
}
