using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;
using Identite.Application.Echanges;

namespace Identite.Application.Ecoles.Commands.ModifierParametresEcole;

/// <summary>Paramètres de l'école courante. Logo = clé dans le stockage de fichiers.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ModifierParametresEcoleCommand(TypePeriodeDto TypePeriode, int Bareme, string Devise, string? Logo = null) : ICommand<Result>;
