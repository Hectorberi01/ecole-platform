using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Application.Documents;

/// <summary>
/// Document figé et numéroté. Le PDF (avec son QR) est rendu APRÈS le commit, sur DocumentDelivre : le bucket est verrouillé,
/// un fichier déposé par une transaction annulée ne pourrait plus être supprimé.
/// </summary>
internal sealed class Delivrance(IDocumentRepository documents, ISequenceDocuments sequences, IDonneesEleve donnees, TimeProvider temps)
{
    public const string Gabarit = "administratif/document";

    public async Task<Result<Document>> DelivrerAsync(EcoleId ecole, Guid eleve, TypeDocument type, CancellationToken cancellationToken)
    {
        if (await donnees.ChampsAsync(eleve, cancellationToken) is not { } champs)
        {
            return AdministratifErrors.EleveInconnu;
        }

        var contenu = ContenuFige.Depuis(champs);
        if (contenu.IsFailure)
        {
            return contenu.Error;
        }

        var annee = temps.GetUtcNow().Year;
        var numero = NumeroDocument.Generer(type, annee, await sequences.ProchaineAsync(type, annee, cancellationToken));
        var cle = $"documents/{ecole.Value}/{numero.Valeur}.pdf";
        var document = Document.Delivrer(ecole, eleve, type, numero, contenu.Value, cle, temps);
        if (document.IsFailure)
        {
            return document.Error;
        }

        documents.Add(document.Value);
        return document.Value;
    }
}
