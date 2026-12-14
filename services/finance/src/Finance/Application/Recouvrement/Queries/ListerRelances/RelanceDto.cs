namespace Finance.Application.Recouvrement.Queries.ListerRelances;

/// <summary>Dossier ouvert, avec le reste en retard à jour et la dernière action.</summary>
public sealed record RelanceDto(
    Guid DossierId,
    Guid EleveId,
    string Eleve,
    string? Classe,
    string Palier,
    DateOnly OuvertLe,
    DateOnly EnRetardDepuis,
    long Reste,
    DateOnly? PromesseJusquau,
    string? DerniereAction,
    DateTimeOffset? DerniereActionLe,
    string? DernierResultat,
    bool CourrierRemis);
