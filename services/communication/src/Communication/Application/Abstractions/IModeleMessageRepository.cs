using Communication.Domain.Modeles;

namespace Communication.Application.Abstractions;

/// <summary>Dépôts de l'école courante.</summary>
public interface IModeleMessageRepository
{
    void Add(ModeleMessage modele);

    Task<ModeleMessage?> PourAsync(EvenementDeclencheur evenement, Langue langue, CancellationToken cancellationToken);

    Task<IReadOnlyList<ModeleMessage>> DeLEcoleAsync(CancellationToken cancellationToken);
}
