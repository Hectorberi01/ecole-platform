using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Communication.Application.Annonces.Queries.ListerAnnonces;

/// <summary>Annonces publiées de l'école, des plus récentes aux plus anciennes.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record ListerAnnoncesQuery : IQuery<Result<IReadOnlyList<AnnonceDto>>>;
