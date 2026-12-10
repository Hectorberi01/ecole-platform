using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Mobilite.Commands.LibererEleve;

/// <summary>L'école d'origine délivre l'exeat : la suite du transfert est automatique.</summary>
[Autoriser(Roles.Directeur)]
public sealed record LibererEleveCommand(Guid DemandeTransfertId) : ICommand<Result>;
