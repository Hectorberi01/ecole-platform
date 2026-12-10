using Communication.Application.Echanges;

namespace Communication.Api.Endpoints;

public sealed record ModeleRequete(LangueDto Langue, string Contenu);
