namespace Scolarite.Contracts.V1;

/// <summary>Topic transfert : le nouveau dossier est ouvert dans l'école d'accueil.</summary>
public sealed record EleveAccueilliParTransfert(Guid DemandeTransfertId, Guid IdentiteEleveId, Guid EcoleAccueilId, Guid EleveAccueilId, DateTimeOffset AccueilliLe);
