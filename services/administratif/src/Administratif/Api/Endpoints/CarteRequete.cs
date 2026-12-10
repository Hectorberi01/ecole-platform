namespace Administratif.Api.Endpoints;

/// <summary>Photo : clé du fichier déjà déposé (photo de la fiche élève).</summary>
public sealed record CarteRequete(Guid AnneeScolaireId, string Photo);
