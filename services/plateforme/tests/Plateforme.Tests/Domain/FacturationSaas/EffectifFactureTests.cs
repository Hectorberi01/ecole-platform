using Plateforme.Domain.FacturationSaas;
using Plateforme.Tests.Domain.Builders;

namespace Plateforme.Tests.Domain.FacturationSaas;

public sealed class EffectifFactureTests
{
    [Fact]
    public void Un_eleve_n_est_compte_qu_une_fois()
    {
        var effectif = EffectifFacture.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), Temps.Au(2026, 9, 1));
        var eleve = Guid.CreateVersion7();

        effectif.Ajouter(eleve).ShouldBeTrue();
        effectif.Ajouter(eleve).ShouldBeFalse();
        effectif.Ajouter(Guid.CreateVersion7()).ShouldBeTrue();

        effectif.Nombre.ShouldBe(2);
        effectif.Retirer(eleve).ShouldBeTrue();
        effectif.Nombre.ShouldBe(1);
    }

    [Fact]
    public void Le_rapprochement_ajoute_les_manquants_et_retire_les_transferes_sans_toucher_aux_inscrits_recents()
    {
        var effectif = EffectifFacture.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), Temps.Au(2026, 9, 1));
        var compte = Guid.CreateVersion7();
        var perdu = Guid.CreateVersion7();
        var transfere = Guid.CreateVersion7();
        var recent = Guid.CreateVersion7();
        effectif.Ajouter(compte);
        effectif.Ajouter(transfere);
        effectif.Ajouter(recent);

        var ecart = effectif.Rapprocher([compte, perdu], [transfere]);

        ecart.ShouldBe(new Rapprochement(1, 1, 1));
        effectif.Eleves.ShouldBe([compte, recent, perdu], ignoreOrder: true);
        effectif.Rapprocher([compte, perdu], [transfere]).ShouldBe(new Rapprochement(0, 0, 1));
    }

    [Fact]
    public void Le_rapprochement_ne_recompte_pas_un_eleve_retire_par_transfert_apres_l_instantane()
    {
        var effectif = EffectifFacture.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), Temps.Au(2026, 9, 1));
        var parti = Guid.CreateVersion7();
        effectif.Ajouter(parti);
        effectif.Retirer(parti);

        // Instantané pris avant la clôture du transfert, reçu après EleveTransfere.
        effectif.Rapprocher([parti], []).Ajoutes.ShouldBe(0);

        effectif.Nombre.ShouldBe(0);
    }
}
