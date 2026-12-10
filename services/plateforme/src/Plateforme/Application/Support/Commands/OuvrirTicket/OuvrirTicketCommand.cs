using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Application.Support.Commands.OuvrirTicket;

/// <summary>Demande d'aide du personnel de l'école courante.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur, Roles.Censeur, Roles.Secretaire, Roles.Intendant, Roles.Caissier, Roles.Comptable, Roles.Enseignant, Roles.Surveillant)]
public sealed record OuvrirTicketCommand(string Sujet, string Message) : ICommand<Result<Guid>>;
