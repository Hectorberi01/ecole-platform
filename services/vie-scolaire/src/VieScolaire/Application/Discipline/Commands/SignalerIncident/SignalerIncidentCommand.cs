using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.Discipline.Commands.SignalerIncident;

/// <summary>Gravité de 1 à 4 ; élèves impliqués.</summary>
[Autoriser(Roles.Surveillant, Roles.Enseignant)]
public sealed record SignalerIncidentCommand(DateOnly Date, string Description, int Gravite, IReadOnlyList<Guid> Eleves) : ICommand<Result<Guid>>;
