using Scolarite.Domain.Mobilite;

namespace Scolarite.Application.Abstractions;

/// <summary>Identités plateforme : non filtrées par école.</summary>
public interface IIdentiteEleveRepository
{
    void Add(IdentiteEleve identite);

    Task<IdentiteEleve?> GetAsync(IdentiteEleveId id, CancellationToken cancellationToken);

    /// <summary>Identités portant cette empreinte (doublons possibles).</summary>
    Task<IReadOnlyList<IdentiteEleve>> ParEmpreinteAsync(EmpreinteDedoublonnage empreinte, CancellationToken cancellationToken);
}
