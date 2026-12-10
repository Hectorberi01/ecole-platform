namespace Scolarite.Application.Mobilite.Queries.ObtenirTransfert;

public sealed record TransfertDto(
    Guid Id,
    Guid EleveId,
    Guid EcoleOrigineId,
    Guid EcoleAccueilId,
    string Statut,
    DateTimeOffset DemandeeLe,
    Guid? ClasseAccueilId,
    string? MotifReport,
    string? MotifAnnulation);
