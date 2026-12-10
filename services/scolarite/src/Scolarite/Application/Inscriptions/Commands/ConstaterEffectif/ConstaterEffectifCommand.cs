using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Application.Inscriptions.Commands.ConstaterEffectif;

/// <summary>Tâche mensuelle : publie l'effectif de l'année en cours au jour donné (EffectifConstate). Rien hors année scolaire.</summary>
[Autoriser(Systeme = true)]
public sealed record ConstaterEffectifCommand(DateOnly Jour) : ICommand<Result>;
