using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Documents;

/// <summary>Document officiel délivré (AD-01) : numéroté, contenu figé, vérifiable par QR. Il ne se modifie jamais : il s'annule.</summary>
public sealed class Document : AggregateRoot<DocumentId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Document()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Document(DocumentId id, Guid tenantId, Guid eleve, TypeDocument type, NumeroDocument numero, ContenuFige contenu, string pdf, DateTimeOffset delivreLe)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Type = type;
        Numero = numero;
        Contenu = contenu;
        Pdf = pdf;
        DelivreLe = delivreLe;
        Jeton = JetonVerification.Generer();
        Statut = StatutDocument.Delivre;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public TypeDocument Type { get; private set; }

    public NumeroDocument Numero { get; private set; }

    public ContenuFige Contenu { get; private set; }

    public JetonVerification Jeton { get; private set; }

    public string Pdf { get; private set; }

    public DateTimeOffset DelivreLe { get; private set; }

    public StatutDocument Statut { get; private set; }

    public string? MotifAnnulation { get; private set; }

    public static Result<Document> Delivrer(EcoleId ecole, Guid eleve, TypeDocument type, NumeroDocument numero, ContenuFige contenu, string pdf, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(numero);
        ArgumentNullException.ThrowIfNull(contenu);
        ArgumentNullException.ThrowIfNull(temps);
        if (string.IsNullOrWhiteSpace(pdf) || pdf.Any(char.IsWhiteSpace) || pdf.Contains("..", StringComparison.Ordinal))
        {
            return DocumentsErrors.PdfInvalide;
        }

        var document = new Document(DocumentId.Nouveau(), ecole.Value, eleve, type, numero, contenu, pdf, temps.GetUtcNow());
        document.Raise(new DocumentDelivre(document.Id, eleve, type, numero.Valeur, document.DelivreLe));
        return document;
    }

    /// <summary>Vrai seulement pour le bon jeton d'un document non annulé.</summary>
    public bool EstAuthentique(string jeton) => Statut == StatutDocument.Delivre && Jeton.Correspond(jeton);

    public Result Annuler(string motif, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutDocument.Annule)
        {
            return Result.Failure(DocumentsErrors.DejaAnnule);
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(DocumentsErrors.MotifObligatoire);
        }

        Statut = StatutDocument.Annule;
        MotifAnnulation = motif.Trim();
        Raise(new DocumentAnnule(Id, Numero.Valeur, temps.GetUtcNow()));
        return Result.Success();
    }
}
