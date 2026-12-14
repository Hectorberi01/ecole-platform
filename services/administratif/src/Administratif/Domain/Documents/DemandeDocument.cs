using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Administratif.Domain.Documents;

/// <summary>Demande d'un document par un parent ou par le secrétariat ; servie par un Document délivré, ou refusée avec un motif.</summary>
public sealed class DemandeDocument : AggregateRoot<DemandeDocumentId>, ITenantOwned
{
    private DemandeDocument(DemandeDocumentId id, Guid tenantId, Guid eleve, TypeDocument type, Guid demandeur, DateTimeOffset demandeeLe)
        : base(id)
    {
        TenantId = tenantId;
        Eleve = eleve;
        Type = type;
        Demandeur = demandeur;
        DemandeeLe = demandeeLe;
        Statut = StatutDemande.EnAttente;
    }

    public Guid TenantId { get; private set; }

    public Guid Eleve { get; private set; }

    public TypeDocument Type { get; private set; }

    public Guid Demandeur { get; private set; }

    public DateTimeOffset DemandeeLe { get; private set; }

    public StatutDemande Statut { get; private set; }

    public DocumentId? Document { get; private set; }

    public string? MotifRefus { get; private set; }

    /// <summary>Demandée par un parent (ou l'élève) plutôt que par le secrétariat : le motif de refus lui est affiché.</summary>
    public bool ParLaFamille { get; private set; }

    public static DemandeDocument Demander(EcoleId ecole, Guid eleve, TypeDocument type, Guid demandeur, TimeProvider temps, bool parLaFamille = false)
    {
        ArgumentNullException.ThrowIfNull(temps);
        return new DemandeDocument(DemandeDocumentId.Nouveau(), ecole.Value, eleve, type, demandeur, temps.GetUtcNow()) { ParLaFamille = parLaFamille };
    }

    public Result Servir(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (Statut != StatutDemande.EnAttente)
        {
            return Result.Failure(DocumentsErrors.TransitionInterdite(Statut, StatutDemande.Delivree));
        }

        if (document.Eleve != Eleve || document.Type != Type || document.TenantId != TenantId)
        {
            return Result.Failure(DocumentsErrors.AutreDemande);
        }

        Statut = StatutDemande.Delivree;
        Document = document.Id;
        return Result.Success();
    }

    /// <summary>Ex. certificat de radiation différé : le motif est visible du parent, sans montant.</summary>
    public Result Refuser(string motif)
    {
        if (Statut != StatutDemande.EnAttente)
        {
            return Result.Failure(DocumentsErrors.TransitionInterdite(Statut, StatutDemande.Refusee));
        }

        if (string.IsNullOrWhiteSpace(motif))
        {
            return Result.Failure(DocumentsErrors.MotifObligatoire);
        }

        Statut = StatutDemande.Refusee;
        MotifRefus = motif.Trim();
        return Result.Success();
    }
}
