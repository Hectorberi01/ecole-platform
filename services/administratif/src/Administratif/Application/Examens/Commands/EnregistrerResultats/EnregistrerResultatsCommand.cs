using BuildingBlocks.Application.Messaging;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Examens.Commands.EnregistrerResultats;

/// <summary>Moyennes officielles des candidats de la session (admis à partir de 10).</summary>
[Autoriser(Roles.Secretaire)]
public sealed record EnregistrerResultatsCommand(Guid SessionId, IReadOnlyList<ResultatSaisi> Resultats) : ICommand<Result<int>>;
