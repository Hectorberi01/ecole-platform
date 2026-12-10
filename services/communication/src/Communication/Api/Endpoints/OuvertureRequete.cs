namespace Communication.Api.Endpoints;

public sealed record OuvertureRequete(string Sujet, IReadOnlyList<Guid> Destinataires, string Texte);
