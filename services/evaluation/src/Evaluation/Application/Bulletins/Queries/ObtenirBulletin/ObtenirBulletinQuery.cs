using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Queries.ObtenirBulletin;

/// <summary>Bulletin d'un élève pour une période. Parent et élève ne voient que le bulletin publié.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ObtenirBulletinQuery(Guid EleveId, Guid PeriodeId) : IQuery<Result<BulletinDto>>, IConcerneEleve;
