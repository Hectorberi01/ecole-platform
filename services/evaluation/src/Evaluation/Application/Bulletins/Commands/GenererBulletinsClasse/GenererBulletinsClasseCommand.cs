using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Evaluation.Application.Bulletins.Commands.GenererBulletinsClasse;

/// <summary>Bulletins de la période pour chaque élève de la classe : moyennes par matière (notes publiées), générale, rangs. Renvoie le nombre créé.</summary>
[Autoriser(Roles.Censeur)]
public sealed record GenererBulletinsClasseCommand(Guid ClasseId, Guid PeriodeId) : ICommand<Result<int>>;
