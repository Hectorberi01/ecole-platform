using BuildingBlocks.Domain;

namespace Reporting.Application.Abstractions;

/// <summary>Écoles du même groupe scolaire (copie locale des événements d'Identite), l'école elle-même comprise.</summary>
public interface IAnnuaireGroupes
{
    Task<IReadOnlyList<EcoleId>> EcolesDuGroupeAsync(EcoleId ecole, CancellationToken cancellationToken);
}
