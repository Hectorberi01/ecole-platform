using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Messagerie.Queries.RechercherParents;

/// <summary>Parents ayant un compte, retrouvés par le nom ou les prénoms de leur enfant (2 caractères au moins), 20 au plus.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record RechercherParentsQuery(string Recherche) : IQuery<Result<IReadOnlyList<ParentDestinataireDto>>>;
