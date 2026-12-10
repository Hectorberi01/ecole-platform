using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

/// <summary>PDF du bulletin (Accept: application/pdf), mêmes règles d'accès.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record TelechargerBulletinQuery(Guid EleveId, Guid PeriodeId) : IQuery<Result<BuildingBlocks.Application.Documents.Fichier>>, IConcerneEleve;
