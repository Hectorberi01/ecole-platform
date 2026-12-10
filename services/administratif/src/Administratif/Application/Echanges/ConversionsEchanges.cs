using Administratif.Domain.Archives;
using Administratif.Domain.Documents;
using Administratif.Domain.Examens;

namespace Administratif.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static NatureElement VersDomaine(this NatureElementDto valeur) =>
        valeur switch
        {
            NatureElementDto.Inscription => NatureElement.Inscription,
            NatureElementDto.Bulletin => NatureElement.Bulletin,
            NatureElementDto.DecisionConseil => NatureElement.DecisionConseil,
            NatureElementDto.Document => NatureElement.Document,
            NatureElementDto.Transfert => NatureElement.Transfert,
            NatureElementDto.Sortie => NatureElement.Sortie,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static NatureElementDto VersDto(this NatureElement valeur) =>
        valeur switch
        {
            NatureElement.Inscription => NatureElementDto.Inscription,
            NatureElement.Bulletin => NatureElementDto.Bulletin,
            NatureElement.DecisionConseil => NatureElementDto.DecisionConseil,
            NatureElement.Document => NatureElementDto.Document,
            NatureElement.Transfert => NatureElementDto.Transfert,
            NatureElement.Sortie => NatureElementDto.Sortie,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeDocument VersDomaine(this TypeDocumentDto valeur) =>
        valeur switch
        {
            TypeDocumentDto.CertificatScolarite => TypeDocument.CertificatScolarite,
            TypeDocumentDto.AttestationFrequentation => TypeDocument.AttestationFrequentation,
            TypeDocumentDto.AttestationReussite => TypeDocument.AttestationReussite,
            TypeDocumentDto.CertificatRadiation => TypeDocument.CertificatRadiation,
            TypeDocumentDto.DossierTransfert => TypeDocument.DossierTransfert,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeDocumentDto VersDto(this TypeDocument valeur) =>
        valeur switch
        {
            TypeDocument.CertificatScolarite => TypeDocumentDto.CertificatScolarite,
            TypeDocument.AttestationFrequentation => TypeDocumentDto.AttestationFrequentation,
            TypeDocument.AttestationReussite => TypeDocumentDto.AttestationReussite,
            TypeDocument.CertificatRadiation => TypeDocumentDto.CertificatRadiation,
            TypeDocument.DossierTransfert => TypeDocumentDto.DossierTransfert,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeExamen VersDomaine(this TypeExamenDto valeur) =>
        valeur switch
        {
            TypeExamenDto.Cep => TypeExamen.Cep,
            TypeExamenDto.Bepc => TypeExamen.Bepc,
            TypeExamenDto.Bac => TypeExamen.Bac,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeExamenDto VersDto(this TypeExamen valeur) =>
        valeur switch
        {
            TypeExamen.Cep => TypeExamenDto.Cep,
            TypeExamen.Bepc => TypeExamenDto.Bepc,
            TypeExamen.Bac => TypeExamenDto.Bac,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
