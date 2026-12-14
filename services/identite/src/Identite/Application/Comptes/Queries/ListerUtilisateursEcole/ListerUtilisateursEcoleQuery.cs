using BuildingBlocks.Application.Lecture;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Comptes.Queries.ListerUtilisateursEcole;

/// <summary>Utilisateurs de l'école courante. Recherche sur le nom, le téléphone ou l'e-mail ; Role = nom de claim.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ListerUtilisateursEcoleQuery(Pagination Pagination, string? Recherche = null, string? Role = null)
    : IQuery<Result<Page<UtilisateurEcoleDto>>>;
