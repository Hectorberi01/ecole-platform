using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Domain.Personnel;

namespace Rh.Domain.Contrats;

/// <summary>Contrat de travail (RH-02) : salaire mensuel (titulaire, CDD) ou taux horaire (vacataire). Un seul en cours par employé.</summary>
public sealed class Contrat : AggregateRoot<ContratId>, ITenantOwned
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Contrat()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Contrat(ContratId id, Guid tenantId, EmployeId employe, TypeContrat type, PeriodeContrat periode, SalaireMensuel? salaire, TauxHoraire? taux)
        : base(id)
    {
        TenantId = tenantId;
        Employe = employe;
        Type = type;
        Periode = periode;
        Salaire = salaire;
        Taux = taux;
        Statut = StatutContrat.EnCours;
    }

    public Guid TenantId { get; private set; }

    public EmployeId Employe { get; private set; }

    public TypeContrat Type { get; private set; }

    public PeriodeContrat Periode { get; private set; }

    public SalaireMensuel? Salaire { get; private set; }

    public TauxHoraire? Taux { get; private set; }

    public StatutContrat Statut { get; private set; }

    /// <summary>contratEnCours : l'employé a déjà un contrat en cours dans l'école.</summary>
    public static Result<Contrat> Signer(
        Employe employe, TypeContrat type, PeriodeContrat periode, SalaireMensuel? salaire, TauxHoraire? taux, bool contratEnCours, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(employe);
        ArgumentNullException.ThrowIfNull(periode);
        ArgumentNullException.ThrowIfNull(temps);
        if (!employe.EstActif)
        {
            return ContratsErrors.EmployeSorti;
        }

        if (contratEnCours)
        {
            return ContratsErrors.ContratDejaEnCours;
        }

        var remunerationValide = type == TypeContrat.Vacataire ? taux is not null && salaire is null : salaire is not null && taux is null;
        if (!remunerationValide)
        {
            return ContratsErrors.RemunerationIncoherente;
        }

        if (type == TypeContrat.Cdd && periode.Fin is null)
        {
            return ContratsErrors.FinObligatoire;
        }

        var contrat = new Contrat(ContratId.Nouveau(), employe.TenantId, employe.Id, type, periode, salaire, taux);
        contrat.Raise(new ContratSigne(contrat.Id, employe.Id, type, periode.Debut, periode.Fin, temps.GetUtcNow()));
        return contrat;
    }

    public Result Terminer(DateOnly fin, TimeProvider temps)
    {
        ArgumentNullException.ThrowIfNull(temps);
        if (Statut == StatutContrat.Termine)
        {
            return Result.Failure(ContratsErrors.DejaTermine);
        }

        if (fin < Periode.Debut)
        {
            return Result.Failure(ContratsErrors.PeriodeInvalide);
        }

        Periode = Periode.TermineeLe(fin);
        Statut = StatutContrat.Termine;
        Raise(new ContratTermine(Id, Employe, fin, temps.GetUtcNow()));
        return Result.Success();
    }
}
