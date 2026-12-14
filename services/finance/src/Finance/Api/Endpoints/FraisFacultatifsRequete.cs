using Finance.Application.Echanges;

namespace Finance.Api.Endpoints;

public sealed record FraisFacultatifsRequete(Guid ClasseId, IReadOnlyList<TypeFraisDto> Types);
