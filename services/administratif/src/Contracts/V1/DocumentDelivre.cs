namespace Administratif.Contracts.V1;

/// <summary>Topic document : Type = CertificatScolarite, AttestationFrequentation, AttestationReussite, CertificatRadiation ou DossierTransfert.</summary>
public sealed record DocumentDelivre(Guid DocumentId, Guid EleveId, string Type, string Numero, DateTimeOffset DelivreLe);
