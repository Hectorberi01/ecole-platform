using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Eleves.Commands.ProposerReinscription;

/// <summary>Interne (DecisionConseilPrise : Passage ou Redoublement) : la secrétaire voit l'élève à réinscrire.</summary>
[Autoriser(Systeme = true)]
public sealed record ProposerReinscriptionCommand(Guid EleveId, bool Redouble) : ICommand<Result>;
