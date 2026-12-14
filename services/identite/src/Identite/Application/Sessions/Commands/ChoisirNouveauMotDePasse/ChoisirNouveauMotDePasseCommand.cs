using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Sessions.Commands.ChoisirNouveauMotDePasse;

/// <summary>Code reçu par e-mail et nouveau mot de passe ; les sessions ouvertes sont fermées.</summary>
[Public]
[SansEcole]
public sealed record ChoisirNouveauMotDePasseCommand(Guid DemandeId, string Code, string NouveauMotDePasse) : ICommand<Result>;
