using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.GenererPdfDocument;

/// <summary>Interne (DocumentDelivre, après le commit) : PDF du document, à sa clé définitive. Idempotente : un fichier présent n'est pas réécrit.</summary>
[Autoriser(Systeme = true)]
public sealed record GenererPdfDocumentCommand(Guid DocumentId) : ICommand<Result>;
