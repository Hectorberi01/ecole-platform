using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Inscriptions.Commands.AnnulerInscription;

[Autoriser(Roles.Secretaire, Roles.Directeur)]
public sealed record AnnulerInscriptionCommand(Guid InscriptionId, string Motif) : ICommand<Result>;
