using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace VieScolaire.Domain.CahierDeTextes;

/// <summary>Ce qui a été fait en classe pendant une séance, et les devoirs donnés (visibles des élèves et des parents).</summary>
public sealed class EntreeCahierDeTextes : AggregateRoot<EntreeCahierDeTextesId>, ITenantOwned
{
    private readonly List<Devoir> _devoirs = [];

    private EntreeCahierDeTextes(EntreeCahierDeTextesId id, Guid tenantId, Guid classe, string matiere, DateOnly date, Guid? seance, Guid enseignant, string contenu)
        : base(id)
    {
        TenantId = tenantId;
        Classe = classe;
        Matiere = matiere;
        Date = date;
        Seance = seance;
        Enseignant = enseignant;
        Contenu = contenu;
    }

    public Guid TenantId { get; private set; }

    public Guid Classe { get; private set; }

    public string Matiere { get; private set; }

    public DateOnly Date { get; private set; }

    public Guid? Seance { get; private set; }

    public Guid Enseignant { get; private set; }

    public string Contenu { get; private set; }

    public IReadOnlyCollection<Devoir> Devoirs => _devoirs.AsReadOnly();

    public static Result<EntreeCahierDeTextes> Remplir(EcoleId ecole, Guid classe, string matiere, DateOnly date, Guid? seance, Guid enseignant, string contenu)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(matiere);
        return ContenuValide(contenu)
            ? new EntreeCahierDeTextes(EntreeCahierDeTextesId.Nouveau(), ecole.Value, classe, matiere.Trim().ToUpperInvariant(), date, seance, enseignant, contenu.Trim())
            : CahierDeTextesErrors.ContenuInvalide;
    }

    public Result Corriger(Guid auteur, string contenu)
    {
        if (auteur != Enseignant)
        {
            return Result.Failure(CahierDeTextesErrors.PasLAuteur);
        }

        if (!ContenuValide(contenu))
        {
            return Result.Failure(CahierDeTextesErrors.ContenuInvalide);
        }

        Contenu = contenu.Trim();
        return Result.Success();
    }

    public Result<DevoirId> DonnerDevoir(Guid auteur, string consigne, DateOnly remise, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (auteur != Enseignant)
        {
            return CahierDeTextesErrors.PasLAuteur;
        }

        if (string.IsNullOrWhiteSpace(consigne) || consigne.Trim().Length is < 3 or > 2000)
        {
            return CahierDeTextesErrors.ConsigneInvalide;
        }

        var date = DateRemise.Apres(Date, remise);
        if (date.IsFailure)
        {
            return date.Error;
        }

        var devoir = Devoir.Creer(consigne, date.Value);
        _devoirs.Add(devoir);
        Raise(new DevoirDonne(Id, devoir.Id, Classe, Matiere, remise, temps.GetUtcNow()));
        return devoir.Id;
    }

    private static bool ContenuValide(string contenu) => !string.IsNullOrWhiteSpace(contenu) && contenu.Trim().Length is >= 3 and <= 4000;
}
