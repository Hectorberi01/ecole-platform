using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Identite.Application.Ecoles.Commands.ModifierCoordonneesEcole;

/// <summary>Adresse, téléphone et e-mail de l'école courante ; champ vide : effacé.</summary>
[Autoriser(Roles.Fondateur, Roles.Directeur)]
public sealed record ModifierCoordonneesEcoleCommand(string? Adresse, string? Telephone, string? Email) : ICommand<Result>;
