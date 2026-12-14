using Administratif.Domain.Documents;

namespace Administratif.Application.Abstractions;

public interface IDocumentRepository
{
    void Add(Document document);

    Task<Document?> GetAsync(DocumentId id, CancellationToken cancellationToken);

    /// <summary>Documents délivrés à un élève, des plus récents aux plus anciens.</summary>
    Task<IReadOnlyList<Document>> DeLEleveAsync(Guid eleve, CancellationToken cancellationToken);

    /// <summary>Registre de l'école : documents délivrés, des plus récents aux plus anciens.</summary>
    Task<IReadOnlyList<Document>> DeLEcoleAsync(CancellationToken cancellationToken);

    Task<Document?> ParNumeroAsync(string numero, CancellationToken cancellationToken);

    /// <summary>Toutes écoles : vérification publique par le jeton du QR.</summary>
    Task<Document?> ParJetonAsync(string jeton, CancellationToken cancellationToken);
}
