using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Queries.BulletinsExternes;

/// <summary>Bulletins d'autres écoles de l'élève (transfert ou saisie), du plus récent au plus ancien.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record BulletinsExternesQuery(Guid EleveId) : IQuery<Result<IReadOnlyList<BulletinExterneDto>>>, IConcerneEleve;
