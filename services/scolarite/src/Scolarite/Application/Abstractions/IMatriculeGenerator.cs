using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;

namespace Scolarite.Application.Abstractions;

/// <summary>Prochain matricule de l'école pour l'année (séquence par école, sans doublon).</summary>
public interface IMatriculeGenerator
{
    Task<Matricule> NextAsync(EcoleId ecole, int annee, CancellationToken cancellationToken);
}
