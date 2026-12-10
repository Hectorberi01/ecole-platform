using Administratif.Application.Echanges;
using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.OuvrirSessionExamen;

[Autoriser(Roles.Directeur)]
public sealed record OuvrirSessionExamenCommand(TypeExamenDto Type, int Annee, DateOnly DateLimiteInscription) : ICommand<Result<Guid>>;
