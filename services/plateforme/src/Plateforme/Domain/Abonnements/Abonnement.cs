using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;

namespace Plateforme.Domain.Abonnements;

/// <summary>Abonnement d'une école à une offre : prix et quota figés à la souscription, revus au renouvellement.</summary>
public sealed class Abonnement : AggregateRoot<AbonnementId>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Abonnement()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Abonnement(AbonnementId id, EcoleId ecole, OffreId offre, PrixParEleve prix, QuotaSmsInclus quotaSms, PeriodeAbonnement periode)
        : base(id)
    {
        Ecole = ecole;
        Offre = offre;
        Prix = prix;
        QuotaSms = quotaSms;
        Periode = periode;
        Statut = StatutAbonnement.Actif;
    }

    public EcoleId Ecole { get; private set; }

    public OffreId Offre { get; private set; }

    public PrixParEleve Prix { get; private set; }

    public QuotaSmsInclus QuotaSms { get; private set; }

    public PeriodeAbonnement Periode { get; private set; }

    public StatutAbonnement Statut { get; private set; }

    /// <summary>Début de la dernière période facturée : une période n'est facturée qu'une fois.</summary>
    public DateOnly? PeriodeFacturee { get; private set; }

    public bool AFacturer(DateOnly aujourdhui) => Statut == StatutAbonnement.Actif && aujourdhui >= Periode.Debut && PeriodeFacturee != Periode.Debut;

    public static Result<Abonnement> Souscrire(EcoleId ecole, Offre offre, PeriodeAbonnement periode, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(offre);
        ArgumentNullException.ThrowIfNull(periode);
        ArgumentNullException.ThrowIfNull(temps);
        if (!offre.EstProposee)
        {
            return AbonnementsErrors.OffreRetiree;
        }

        var abonnement = new Abonnement(AbonnementId.Nouveau(), ecole, offre.Id, offre.Prix, offre.QuotaSms, periode);
        abonnement.LeverActive(temps.GetUtcNow());
        return abonnement;
    }

    /// <summary>Facture impayée : l'école est suspendue tant que l'abonnement l'est.</summary>
    public Result Suspendre(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutAbonnement.Actif)
        {
            return Result.Failure(AbonnementsErrors.TransitionInterdite(Statut, StatutAbonnement.Suspendu));
        }

        Statut = StatutAbonnement.Suspendu;
        Raise(new AbonnementSuspendu(Id, Ecole, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Reactiver(TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut != StatutAbonnement.Suspendu)
        {
            return Result.Failure(AbonnementsErrors.TransitionInterdite(Statut, StatutAbonnement.Actif));
        }

        Statut = StatutAbonnement.Actif;
        LeverActive(temps.GetUtcNow());
        return Result.Success();
    }

    /// <summary>Période suivante, au prix et au quota ACTUELS de l'offre.</summary>
    public Result Renouveler(Offre offre, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(offre);
        ArgumentNullException.ThrowIfNull(temps);
        if (offre.Id != Offre)
        {
            throw new ArgumentException("L'offre doit être celle de l'abonnement.", nameof(offre));
        }

        if (Statut != StatutAbonnement.Actif)
        {
            return Result.Failure(AbonnementsErrors.TransitionInterdite(Statut, StatutAbonnement.Actif));
        }

        if (!offre.EstProposee)
        {
            return Result.Failure(AbonnementsErrors.OffreRetiree);
        }

        Periode = Periode.Suivante();
        Prix = offre.Prix;
        QuotaSms = offre.QuotaSms;
        Raise(new AbonnementRenouvele(Id, Ecole, Periode.Debut, Periode.Fin, QuotaSms.ParMois, temps.GetUtcNow()));
        return Result.Success();
    }

    public Result Resilier()
    {
        if (Statut == StatutAbonnement.Resilie)
        {
            return Result.Failure(AbonnementsErrors.TransitionInterdite(Statut, StatutAbonnement.Resilie));
        }

        Statut = StatutAbonnement.Resilie;
        return Result.Success();
    }

    public Result MarquerFacture(DateOnly aujourdhui)
    {
        if (!AFacturer(aujourdhui))
        {
            return Result.Failure(AbonnementsErrors.DejaFacture);
        }

        PeriodeFacturee = Periode.Debut;
        return Result.Success();
    }

    /// <summary>Montant annuel dû pour l'effectif facturé.</summary>
    public Money MontantPour(int eleves) => Prix.Pour(eleves);

    private void LeverActive(DateTimeOffset maintenant) =>
        Raise(new AbonnementActive(Id, Ecole, Offre, Prix.Montant, QuotaSms.ParMois, Periode.Debut, Periode.Fin, maintenant));
}
