using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using VieScolaire.Application.Echanges;

namespace VieScolaire.Application.Discipline.Commands.ProposerSanction;

/// <summary>Proposée par le surveillant ou un enseignant ; la direction valide. Duree (heures ou jours) pour retenue et exclusion temporaire.</summary>
[Autoriser(Roles.Censeur)]
public sealed record ProposerSanctionCommand(Guid EleveId, TypeSanctionDto Type, DateOnly Debut, int? Duree = null, Guid? IncidentId = null) : ICommand<Result<Guid>>;
