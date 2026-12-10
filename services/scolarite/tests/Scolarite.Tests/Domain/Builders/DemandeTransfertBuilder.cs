using BuildingBlocks.Domain.Results;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Mobilite;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Domain.Builders;

/// <summary>Transfert des Étoiles vers une autre école, hors groupe, poussé jusqu'à l'étape voulue (StatutTransfert suit l'ordre des étapes).</summary>
public sealed class DemandeTransfertBuilder
{
    private bool _memeGroupe;
    private StatutTransfert _jusquA = StatutTransfert.Demande;

    public static DossierTransfert DossierStandard =>
        DossierTransfert.Composer([ElementDossier.EtatCivil, ElementDossier.Tuteurs, ElementDossier.BulletinsPublies]).Value;

    public static EtatCivil EtatCivilStandard => EtatCivil.Creer("Houngbédji", "Afi", Sexe.Feminin, new DateOnly(2014, 3, 2), "Cotonou").Value;

    public DemandeTransfertBuilder DuMemeGroupe()
    {
        _memeGroupe = true;
        return this;
    }

    public DemandeTransfertBuilder JusquA(StatutTransfert statut)
    {
        _jusquA = statut;
        return this;
    }

    public DemandeTransfert Construire()
    {
        var temps = Temps.Au(2027, 1, 5);
        var demande = DemandeTransfert.Demander(IdentiteEleveId.Nouveau(), Ecoles.LesEtoiles, EleveId.Nouveau(), Ecoles.Autre, _memeGroupe, temps).Value;
        var etapes = new (StatutTransfert Statut, Func<Result> Action)[]
        {
            (StatutTransfert.Consenti, () => demande.Consentir(temps)),
            (StatutTransfert.Accepte, () => demande.Accepter(ClasseId.Nouveau(), 3, temps)),
            (StatutTransfert.Libere, () => demande.Liberer(temps)),
            (StatutTransfert.DossierTransfere, () => demande.TransfererDossier(DossierStandard, EtatCivilStandard, temps)),
            (StatutTransfert.Transfere, () => demande.CloturerALOrigine(temps)),
            (StatutTransfert.Accueilli, () => demande.ConfirmerAccueil(EleveId.Nouveau(), temps)),
        };

        foreach (var (statut, action) in etapes)
        {
            if (demande.Statut == _jusquA)
            {
                break;
            }

            if (demande.Statut < statut)
            {
                action().IsSuccess.ShouldBeTrue();
            }
        }

        demande.ClearDomainEvents();
        return demande;
    }
}
