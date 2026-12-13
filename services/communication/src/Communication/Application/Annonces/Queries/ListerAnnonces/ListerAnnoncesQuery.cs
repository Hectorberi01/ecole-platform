using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Annonces.Queries.ListerAnnonces;

/// <summary>Annonces publiées, des plus récentes aux plus anciennes. Famille : celles de l'école, des parents et des classes de ses élèves.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ListerAnnoncesQuery : IQuery<Result<IReadOnlyList<AnnonceDto>>>;
