using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.FacturationSaas.Queries.TelechargerFactureSaas;

/// <summary>PDF d'une facture émise de l'école courante.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Intendant)]
public sealed record TelechargerFactureSaasQuery(Guid FactureId) : IQuery<Result<Fichier>>
{
    public const string Gabarit = "plateforme/facture-saas";
}
