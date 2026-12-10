using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.DelivrerDocument;

/// <summary>Sert la demande : document figé et numéroté, PDF avec QR. Renvoie le numéro.</summary>
[Autoriser(Roles.Secretaire)]
public sealed record DelivrerDocumentCommand(Guid DemandeId) : ICommand<Result<string>>;
