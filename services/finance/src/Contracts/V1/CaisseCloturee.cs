namespace Finance.Contracts.V1;

/// <summary>Topic caisse : Ecart = compté - attendu (négatif : manquant).</summary>
public sealed record CaisseCloturee(Guid SessionId, string Poste, long Attendu, long Compte, long Ecart, string Devise, DateTimeOffset ClotureeLe);
