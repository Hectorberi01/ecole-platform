using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.SeConnecterParMotDePasse;

/// <summary>Personnel : e-mail et mot de passe.</summary>
[Public]
[SansEcole]
public sealed record SeConnecterParMotDePasseCommand(string Email, string MotDePasse, string AppareilId, string? AppareilLibelle = null)
    : ICommand<Result<SessionOuverte>>;
