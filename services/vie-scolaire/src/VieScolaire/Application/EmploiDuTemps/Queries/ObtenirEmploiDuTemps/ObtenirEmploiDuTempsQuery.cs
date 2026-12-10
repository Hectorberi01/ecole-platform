using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Queries.ObtenirEmploiDuTemps;

/// <summary>Emploi du temps publié de la classe.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.Eleve)]
public sealed record ObtenirEmploiDuTempsQuery(Guid ClasseId) : IQuery<Result<EmploiDuTempsDto>>;
