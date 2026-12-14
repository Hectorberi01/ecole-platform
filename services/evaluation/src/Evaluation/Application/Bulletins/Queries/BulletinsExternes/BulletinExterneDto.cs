namespace Evaluation.Application.Bulletins.Queries.BulletinsExternes;

/// <summary>Source : « transfert » (école de la plateforme) ou « saisie » (bulletin papier recopié).</summary>
public sealed record BulletinExterneDto(
    Guid Id,
    Guid EleveId,
    string Ecole,
    string? Annee,
    string Periode,
    string? Classe,
    decimal? Moyenne,
    int? Rang,
    int? Effectif,
    string? Appreciation,
    string Source,
    bool Scan,
    DateTimeOffset EnregistreLe);
