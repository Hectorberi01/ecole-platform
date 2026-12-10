using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Discipline.Commands.ValiderSanction;

/// <summary>La direction valide la proposition (parents prévenus) ou la refuse avec un motif.</summary>
[Autoriser(Roles.Directeur)]
public sealed record ValiderSanctionCommand(Guid SanctionId, bool Validee = true, string? MotifRefus = null) : ICommand<Result>;
