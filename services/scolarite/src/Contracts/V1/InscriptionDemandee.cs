namespace Scolarite.Contracts.V1;

/// <summary>Topic inscription : place réservée, en attente du paiement des frais d'inscription. TypeInscription = Nouvelle, Reinscription ou Transfert.</summary>
public sealed record InscriptionDemandee(Guid InscriptionId, Guid EleveId, Guid ClasseId, Guid AnneeScolaireId, string TypeInscription, DateTimeOffset DemandeeLe);
