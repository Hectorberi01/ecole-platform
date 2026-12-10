using BuildingBlocks.Application.Documents;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Queries.TelechargerDocument;

/// <summary>PDF d'un document délivré : le personnel, ou le parent de l'élève concerné.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant, Roles.Parent, Roles.ParentHistorique)]
public sealed record TelechargerDocumentQuery(Guid DocumentId) : IQuery<Result<Fichier>>;
