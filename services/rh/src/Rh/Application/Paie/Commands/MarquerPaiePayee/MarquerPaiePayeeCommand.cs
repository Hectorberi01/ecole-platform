using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Rh.Application.Paie.Commands.MarquerPaiePayee;

/// <summary>Salaires versés.</summary>
[Autoriser(Roles.Comptable)]
public sealed record MarquerPaiePayeeCommand(int Annee, int Mois) : ICommand<Result>;
