using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Queries.BulletinsExternes;

/// <summary>Scan (ou PDF d'origine) d'un bulletin externe.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique, Roles.Eleve)]
public sealed record ScanBulletinExterneQuery(Guid EleveId, Guid BulletinId) : IQuery<Result<Fichier>>, IConcerneEleve;
