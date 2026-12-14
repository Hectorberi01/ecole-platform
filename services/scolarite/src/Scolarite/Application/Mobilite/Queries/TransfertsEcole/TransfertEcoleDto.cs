namespace Scolarite.Application.Mobilite.Queries.TransfertsEcole;

/// <summary>Arrivee = true : l'école courante accueille. Nom : connu au départ, ou à l'arrivée une fois le dossier transmis.</summary>
public sealed record TransfertEcoleDto(
    Guid Id,
    bool Arrivee,
    Guid EleveId,
    string? NomEleve,
    Guid EcoleOrigineId,
    Guid EcoleAccueilId,
    string Statut,
    DateTimeOffset DemandeeLe,
    bool MemeGroupe,
    Guid? ClasseAccueilId,
    Guid? EleveAccueilId,
    string? MotifReport,
    string? MotifAnnulation);
