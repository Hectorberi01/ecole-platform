using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Queries.LogoEcole;

/// <summary>Logo de l'école courante, pour les écrans et les documents imprimés.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Caissier, Roles.Comptable, Roles.Intendant, Roles.Enseignant, Roles.Surveillant)]
public sealed record LogoEcoleQuery : IQuery<Result<Fichier>>;
