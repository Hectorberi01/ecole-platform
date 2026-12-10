using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Scolarite.Domain.Referentiel;

/// <summary>Classe d'une année scolaire (ex. 6e A, Tle D2). L'effectif vient des inscriptions.</summary>
public sealed class Classe : AggregateRoot<ClasseId>, ITenantOwned
{
    private Classe(ClasseId id, Guid tenantId, AnneeScolaireId anneeScolaireId, Niveau niveau, Serie? serie, NomClasse nom, Capacite capacite)
        : base(id)
    {
        TenantId = tenantId;
        AnneeScolaireId = anneeScolaireId;
        Niveau = niveau;
        Serie = serie;
        Nom = nom;
        Capacite = capacite;
        Statut = StatutClasse.Ouverte;
    }

    public Guid TenantId { get; private set; }

    public AnneeScolaireId AnneeScolaireId { get; private set; }

    public Niveau Niveau { get; private set; }

    public Serie? Serie { get; private set; }

    public NomClasse Nom { get; private set; }

    public Capacite Capacite { get; private set; }

    public StatutClasse Statut { get; private set; }

    public bool EstOuverte => Statut == StatutClasse.Ouverte;

    public static Result<Classe> Creer(
        EcoleId ecole, AnneeScolaireId anneeScolaireId, Niveau niveau, Serie? serie, NomClasse nom, Capacite capacite, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(nom);
        ArgumentNullException.ThrowIfNull(capacite);
        ArgumentNullException.ThrowIfNull(temps);
        if (niveau.ExigeUneSerie() && serie is null)
        {
            return ClasseErrors.SerieObligatoire;
        }

        if (!niveau.ExigeUneSerie() && serie is not null)
        {
            return ClasseErrors.SerieInterdite;
        }

        var classe = new Classe(ClasseId.Nouveau(), ecole.Value, anneeScolaireId, niveau, serie, nom, capacite);
        classe.Raise(new ClasseCreee(classe.Id, classe.TenantId, anneeScolaireId, niveau, serie, nom.Valeur, capacite.Valeur, temps.GetUtcNow()));
        return classe;
    }

    public int PlacesDisponibles(int effectif) => Capacite.PlacesDisponibles(effectif);

    public Result ModifierCapacite(Capacite nouvelle, int effectifActuel, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(nouvelle);
        ArgumentNullException.ThrowIfNull(temps);
        ArgumentOutOfRangeException.ThrowIfNegative(effectifActuel);
        if (!EstOuverte)
        {
            return Result.Failure(ClasseErrors.ClasseFermee);
        }

        if (nouvelle.Valeur < effectifActuel)
        {
            return Result.Failure(ClasseErrors.CapaciteInferieureAEffectif);
        }

        if (nouvelle != Capacite)
        {
            Raise(new CapaciteClasseModifiee(Id, Capacite.Valeur, nouvelle.Valeur, temps.GetUtcNow()));
            Capacite = nouvelle;
        }

        return Result.Success();
    }

    public Result Fermer(int effectifActuel, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        ArgumentOutOfRangeException.ThrowIfNegative(effectifActuel);
        if (!EstOuverte)
        {
            return Result.Failure(ClasseErrors.ClasseFermee);
        }

        if (effectifActuel > 0)
        {
            return Result.Failure(ClasseErrors.ClasseNonVide);
        }

        Statut = StatutClasse.Fermee;
        Raise(new ClasseFermee(Id, temps.GetUtcNow()));
        return Result.Success();
    }
}
