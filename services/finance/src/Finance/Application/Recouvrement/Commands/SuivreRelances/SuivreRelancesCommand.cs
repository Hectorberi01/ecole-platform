using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Finance.Application.Recouvrement.Commands.SuivreRelances;

/// <summary>Tâche quotidienne par école : ouvre, fait monter ou clôt les dossiers de relance. Renvoie le nombre de dossiers touchés.</summary>
[Autoriser(Systeme = true)]
public sealed record SuivreRelancesCommand : ICommand<Result<int>>;
