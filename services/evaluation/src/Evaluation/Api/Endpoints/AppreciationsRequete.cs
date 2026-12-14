using Evaluation.Application.Bulletins.Commands.ApprecierBulletin;

namespace Evaluation.Api.Endpoints;

public sealed record AppreciationsRequete(IReadOnlyList<AppreciationMatiereSaisie> Matieres, string? Generale);
