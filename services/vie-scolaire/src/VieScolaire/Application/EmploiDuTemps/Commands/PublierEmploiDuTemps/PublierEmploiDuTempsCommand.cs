using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Application.EmploiDuTemps.Commands.PublierEmploiDuTemps;

/// <summary>Refusée en cas de conflit (enseignant ou salle déjà pris) avec les emplois du temps publiés. Planifie les séances des 7 prochains jours.</summary>
[Autoriser(Roles.Censeur)]
public sealed record PublierEmploiDuTempsCommand(Guid ClasseId, Guid AnneeScolaireId) : ICommand<Result>;
