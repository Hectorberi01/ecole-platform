using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Recouvrement.Commands.NoterCourrier;

/// <summary>La mise en demeure a été remise ou envoyée à la famille.</summary>
[Autoriser(Roles.Comptable, Roles.Caissier, Roles.Secretaire, Roles.Directeur, Roles.Fondateur)]
public sealed record NoterCourrierCommand(Guid DossierId) : ICommand<Result>;
