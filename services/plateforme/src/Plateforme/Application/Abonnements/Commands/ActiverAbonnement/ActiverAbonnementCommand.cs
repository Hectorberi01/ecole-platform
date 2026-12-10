using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Abonnements.Commands.ActiverAbonnement;

/// <summary>Souscription d'un an à partir de Debut. Prospect : provisionné ; en essai : garde ses données ; suspendue : réactivée.</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record ActiverAbonnementCommand(Guid EcoleId, Guid OffreId, DateOnly Debut) : ICommand<Result<Guid>>;
