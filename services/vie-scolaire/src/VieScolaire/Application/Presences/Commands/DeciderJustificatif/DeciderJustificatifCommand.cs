using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Presences.Commands.DeciderJustificatif;

/// <summary>Accepte le justificatif déposé, ou le refuse avec un motif visible du parent.</summary>
[Autoriser(Roles.Surveillant, Roles.Censeur)]
public sealed record DeciderJustificatifCommand(Guid AbsenceId, bool Accepte, string? MotifRefus = null) : ICommand<Result>;
