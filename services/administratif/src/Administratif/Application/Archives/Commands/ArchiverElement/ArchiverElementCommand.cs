using Administratif.Application.Echanges;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Archives.Commands.ArchiverElement;

/// <summary>Interne (inscription, bulletin, décision, transfert) : élément ajouté au dossier d'archive de l'élève, ouvert au besoin.</summary>
[Autoriser(Systeme = true)]
[SansEcole]
public sealed record ArchiverElementCommand(Guid EcoleId, Guid EleveId, NatureElementDto Nature, Guid Reference, string Libelle, DateOnly Date) : ICommand<Result>
{
    /// <summary>Durée légale de conservation retenue par défaut.</summary>
    public const int ConservationAnnees = 50;
}
