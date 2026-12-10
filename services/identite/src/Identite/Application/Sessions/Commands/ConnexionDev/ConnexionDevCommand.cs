using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.ConnexionDev;

/// <summary>Connexion FACTICE de développement : l'utilisateur choisit ses rôles dans une liste.</summary>
[Public]
[SansEcole]
public sealed record ConnexionDevCommand(string Nom, IReadOnlyList<string> Roles) : ICommand<Result<SessionDto>>;
