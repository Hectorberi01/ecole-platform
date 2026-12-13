using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Inscriptions.Queries.ListerInscriptions;

/// <summary>Inscriptions de l'année (toutes les années si nulle), des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Caissier, Roles.Comptable)]
public sealed record ListerInscriptionsQuery(Guid? AnneeScolaireId = null) : IQuery<Result<IReadOnlyList<InscriptionDto>>>;
