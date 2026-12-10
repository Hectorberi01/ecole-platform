using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.EcolesClientes.Commands.DemarrerEssai;

/// <summary>Essai gratuit : l'école est créée dans les services (EcoleProvisionnee).</summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record DemarrerEssaiCommand(Guid EcoleId, int Jours = 30) : ICommand<Result>;
