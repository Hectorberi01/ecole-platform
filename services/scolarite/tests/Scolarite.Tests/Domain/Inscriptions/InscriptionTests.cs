using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Inscriptions;

public sealed class InscriptionTests
{
    [Fact]
    public void Une_inscription_demandee_occupe_deja_une_place()
    {
        var inscription = new InscriptionBuilder().Construire();

        inscription.Statut.ShouldBe(StatutInscription.Demandee);
        inscription.EstEnCours.ShouldBeTrue();
    }

    [Fact]
    public void Valider_une_nouvelle_inscription_leve_EleveInscrit()
    {
        var inscription = new InscriptionBuilder().Construire();

        inscription.Valider(Temps.Au(2026, 9, 3)).IsSuccess.ShouldBeTrue();

        inscription.Statut.ShouldBe(StatutInscription.Validee);
        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EleveInscrit>().ParTransfert.ShouldBeFalse();
    }

    [Fact]
    public void Valider_une_reinscription_leve_EleveReinscrit()
    {
        var inscription = new InscriptionBuilder().DeType(TypeInscription.Reinscription).Construire();

        inscription.Valider(Temps.Au(2026, 9, 3)).IsSuccess.ShouldBeTrue();

        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EleveReinscrit>();
    }

    [Fact]
    public void Valider_une_inscription_par_transfert_leve_EleveInscrit_par_transfert()
    {
        var inscription = new InscriptionBuilder().DeType(TypeInscription.Transfert).Construire();

        inscription.Valider(Temps.Au(2026, 9, 3)).IsSuccess.ShouldBeTrue();

        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EleveInscrit>().ParTransfert.ShouldBeTrue();
    }

    [Fact]
    public void Valider_deux_fois_echoue()
    {
        var inscription = new InscriptionBuilder().Validee().Construire();

        inscription.Valider(Temps.Au(2026, 9, 4)).Error.ShouldBe(InscriptionErrors.TransitionInterdite(StatutInscription.Validee, StatutInscription.Validee));
    }

    [Fact]
    public void Annuler_une_inscription_validee_libere_la_place()
    {
        var inscription = new InscriptionBuilder().Validee().Construire();

        inscription.Annuler("Départ de la famille", Temps.Au(2026, 9, 20)).IsSuccess.ShouldBeTrue();

        inscription.EstEnCours.ShouldBeFalse();
        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<InscriptionAnnulee>().EtaitValidee.ShouldBeTrue();
    }

    [Fact]
    public void Annuler_sans_motif_echoue()
    {
        var inscription = new InscriptionBuilder().Construire();

        inscription.Annuler(" ", Temps.Au(2026, 9, 20)).Error.ShouldBe(InscriptionErrors.MotifObligatoire);
    }

    [Fact]
    public void Annuler_une_inscription_transferee_echoue()
    {
        var inscription = new InscriptionBuilder().Transferee().Construire();

        inscription.Annuler("Erreur", Temps.Au(2027, 2, 1)).Error
            .ShouldBe(InscriptionErrors.TransitionInterdite(StatutInscription.Transferee, StatutInscription.Annulee));
    }

    [Fact]
    public void Marquer_transferee_une_inscription_validee_libere_la_place()
    {
        var inscription = new InscriptionBuilder().Validee().Construire();

        inscription.MarquerTransferee(Temps.Au(2027, 1, 10)).IsSuccess.ShouldBeTrue();

        inscription.Statut.ShouldBe(StatutInscription.Transferee);
        inscription.EstEnCours.ShouldBeFalse();
        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<InscriptionTransferee>();
    }

    [Fact]
    public void Marquer_transferee_une_inscription_seulement_demandee_echoue()
    {
        var inscription = new InscriptionBuilder().Construire();

        inscription.MarquerTransferee(Temps.Au(2027, 1, 10)).Error
            .ShouldBe(InscriptionErrors.TransitionInterdite(StatutInscription.Demandee, StatutInscription.Transferee));
    }

    [Fact]
    public void Changer_de_classe_une_inscription_validee_leve_EleveChangeDeClasse()
    {
        var inscription = new InscriptionBuilder().Validee().Construire();
        var nouvelle = ClasseId.Nouveau();

        inscription.ChangerDeClasse(nouvelle, Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        inscription.ClasseId.ShouldBe(nouvelle);
        inscription.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EleveChangeDeClasse>();
    }
}
