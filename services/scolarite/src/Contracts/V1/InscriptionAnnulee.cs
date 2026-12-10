namespace Scolarite.Contracts.V1;

/// <summary>Topic inscription : demande ou inscription annulée.</summary>
public sealed record InscriptionAnnulee(Guid InscriptionId, Guid EleveId, Guid AnneeScolaireId, bool EtaitValidee, DateTimeOffset AnnuleeLe);
