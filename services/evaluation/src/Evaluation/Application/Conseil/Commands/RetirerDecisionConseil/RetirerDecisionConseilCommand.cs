using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Evaluation.Application.Echanges;

namespace Evaluation.Application.Conseil.Commands.RetirerDecisionConseil;

/// <summary>Retire la distinction, la sanction ou l'orientation d'un élève avant la clôture du conseil.</summary>
[Autoriser(Roles.Directeur, Roles.Censeur)]
public sealed record RetirerDecisionConseilCommand(Guid ClasseId, Guid PeriodeId, Guid EleveId, CategorieDecisionDto Categorie) : ICommand<Result>;
