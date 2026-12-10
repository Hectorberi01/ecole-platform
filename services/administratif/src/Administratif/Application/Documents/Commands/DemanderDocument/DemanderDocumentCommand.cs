using Administratif.Application.Echanges;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.DemanderDocument;

[Autoriser(Roles.Parent, Roles.Secretaire)]
public sealed record DemanderDocumentCommand(Guid EleveId, TypeDocumentDto Type) : ICommand<Result<Guid>>, IConcerneEleve;
