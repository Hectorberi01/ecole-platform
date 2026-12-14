using BuildingBlocks.Domain;

namespace Scolarite.Application.Abstractions;

/// <summary>Écoles connues (copie locale des événements d'Identite).</summary>
public interface IAnnuaireEcoles
{
    Task<bool> ExisteAsync(EcoleId ecole, CancellationToken cancellationToken);

    Task<bool> MemeGroupeAsync(EcoleId une, EcoleId autre, CancellationToken cancellationToken);

    /// <summary>Toutes les écoles connues, par nom.</summary>
    Task<IReadOnlyList<EcoleAnnuaire>> ToutesAsync(CancellationToken cancellationToken);
}
