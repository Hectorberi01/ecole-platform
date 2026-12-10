using BuildingBlocks.Domain;

namespace Finance.Domain.GrandLivre;

/// <summary>Ligne demandée pour une écriture : compte, sens, montant.</summary>
public sealed record MouvementComptable(CompteComptable Compte, SensEcriture Sens, Money Montant);
