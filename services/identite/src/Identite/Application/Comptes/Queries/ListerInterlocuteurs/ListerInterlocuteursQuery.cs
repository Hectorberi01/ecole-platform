using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Queries.ListerInterlocuteurs;

/// <summary>Personnel de l'école à rencontrer ou à qui écrire : direction, secrétariat, surveillance, enseignants. Nom et rôle seulement.</summary>
[Autoriser(Roles.Parent, Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record ListerInterlocuteursQuery : IQuery<Result<IReadOnlyList<InterlocuteurDto>>>;
