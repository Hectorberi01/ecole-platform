using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.ApprecierBulletin;

/// <summary>Appréciations du bulletin brouillon (par matière, et générale) ; un texte vide est ignoré.</summary>
[Autoriser(Roles.Enseignant, Roles.Censeur, Roles.Directeur)]
public sealed record ApprecierBulletinCommand(Guid EleveId, Guid PeriodeId, IReadOnlyList<AppreciationMatiereSaisie> Matieres, string? Generale = null) : ICommand<Result>;
