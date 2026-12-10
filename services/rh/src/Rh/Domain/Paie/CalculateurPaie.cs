using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Results;
using Rh.Domain.Contrats;
using Rh.Domain.Temps;

namespace Rh.Domain.Paie;

/// <summary>Service de domaine : salaire de base du mois. Mensuel au prorata des jours sous contrat ; vacataire : heures validées × taux horaire.</summary>
public static class CalculateurPaie
{
    public static readonly Error FeuilleManquante = Error.Conflict("paie.feuille-manquante", "Un vacataire est payé sur une feuille d'heures validée du mois.");

    public static Result<Money> SalaireDeBase(Contrat contrat, MoisPaie mois, FeuilleDHeures? feuille)
    {
        ArgumentNullException.ThrowIfNull(contrat);
        ArgumentNullException.ThrowIfNull(mois);
        if (contrat.Type == TypeContrat.Vacataire)
        {
            if (feuille is null || feuille.Statut != StatutFeuille.Validee || feuille.Mois != mois || feuille.Employe != contrat.Employe)
            {
                return FeuilleManquante;
            }

            return contrat.Taux!.Pour(feuille.TotalMinutes);
        }

        var jours = contrat.Periode.JoursEntre(mois.Premier, mois.Dernier);
        var salaire = contrat.Salaire!.Montant;
        return jours == mois.NombreDeJours ? salaire : new Money(checked(salaire.Amount * jours) / mois.NombreDeJours, salaire.Currency);
    }
}
