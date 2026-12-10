using Administratif.Application.Examens.Commands.EnregistrerResultats;

namespace Administratif.Api.Endpoints;

public sealed record ResultatsRequete(IReadOnlyList<ResultatSaisi> Resultats);
