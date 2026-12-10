namespace Administratif.Application.Abstractions;

/// <summary>Données de l'élève à figer dans un document (état civil, matricule, classe), copie locale de Scolarite.</summary>
public interface IDonneesEleve
{
    Task<IReadOnlyDictionary<string, string>?> ChampsAsync(Guid eleve, CancellationToken cancellationToken);
}
