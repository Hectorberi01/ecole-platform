using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Cartes.Queries.CartesAnnee;

/// <summary>Cartes émises pour l'année : édition (1 = première, 2 = réimpression…) et statut.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire)]
public sealed record CartesAnneeQuery(Guid AnneeScolaireId) : IQuery<Result<IReadOnlyList<CarteDto>>>;
