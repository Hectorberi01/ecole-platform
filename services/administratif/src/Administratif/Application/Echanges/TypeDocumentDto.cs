namespace Administratif.Application.Echanges;

/// <summary>Valeurs de TypeDocument acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum TypeDocumentDto
{
    CertificatScolarite,
    AttestationFrequentation,
    AttestationReussite,
    CertificatRadiation,
    DossierTransfert,
}
