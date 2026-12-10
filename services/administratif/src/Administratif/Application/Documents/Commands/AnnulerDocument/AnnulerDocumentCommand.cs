using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.AnnulerDocument;

/// <summary>La vérification publique montrera le document comme annulé.</summary>
[Autoriser(Roles.Directeur)]
public sealed record AnnulerDocumentCommand(Guid DocumentId, string Motif) : ICommand<Result>;
