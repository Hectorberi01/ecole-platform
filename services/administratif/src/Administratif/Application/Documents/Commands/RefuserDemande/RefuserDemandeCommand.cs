using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents.Commands.RefuserDemande;

/// <summary>Clôt une demande sans document ; le motif est affiché à la famille qui l'a faite.</summary>
[Autoriser(Roles.Directeur, Roles.Secretaire)]
public sealed record RefuserDemandeCommand(Guid DemandeId, string Motif) : ICommand<Result>;
