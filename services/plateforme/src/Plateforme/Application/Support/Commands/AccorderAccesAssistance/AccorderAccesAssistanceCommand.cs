using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Support.Commands.AccorderAccesAssistance;

/// <summary>
/// L'administrateur plateforme ouvre à un agent l'accès aux données d'une école, de maintenant à maintenant + Duree (15 min à 24 h).
/// Le ticket ouvert par l'école vaut consentement : il est obligatoire.
/// </summary>
[Autoriser(Roles.AdminPlateforme)]
[SansEcole]
public sealed record AccorderAccesAssistanceCommand(Guid EcoleId, Guid AgentId, Guid TicketId, string Motif, TimeSpan Duree) : ICommand<Result<Guid>>;
