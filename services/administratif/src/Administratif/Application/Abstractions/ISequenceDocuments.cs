using Administratif.Domain.Documents;

namespace Administratif.Application.Abstractions;

/// <summary>Numérotation des documents : séquence par école, type et année, sans trou.</summary>
public interface ISequenceDocuments
{
    Task<int> ProchaineAsync(TypeDocument type, int annee, CancellationToken cancellationToken);
}
