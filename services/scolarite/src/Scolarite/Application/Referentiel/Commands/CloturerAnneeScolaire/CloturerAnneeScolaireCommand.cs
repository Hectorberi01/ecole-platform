using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Referentiel.Commands.CloturerAnneeScolaire;

[Autoriser(Roles.Directeur)]
public sealed record CloturerAnneeScolaireCommand(Guid AnneeScolaireId) : ICommand<Result>;
