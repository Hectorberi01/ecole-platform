using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Recouvrement.Commands.EnvoyerSmsRelance;

/// <summary>SMS de relance envoyé tout de suite aux parents (au plus un toutes les 48 heures).</summary>
[Autoriser(Roles.Comptable, Roles.Caissier, Roles.Secretaire, Roles.Directeur, Roles.Fondateur)]
public sealed record EnvoyerSmsRelanceCommand(Guid DossierId) : ICommand<Result>;
