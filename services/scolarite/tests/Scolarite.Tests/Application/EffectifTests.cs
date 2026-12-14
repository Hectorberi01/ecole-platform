using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application.Inscriptions.Commands.AnnulerInscription;
using Scolarite.Application.Inscriptions.Commands.ConstaterEffectif;
using Scolarite.Application.Inscriptions.Commands.ValiderInscription;
using Scolarite.Application.Referentiel.Commands.FermerClasse;
using Scolarite.Application.Referentiel.Commands.ModifierCapaciteClasse;
using Scolarite.Domain.Referentiel;
using static Scolarite.Tests.Application.Fakes.ScolariteDeTest;
using V1 = Scolarite.Contracts.V1;

namespace Scolarite.Tests.Application;

public sealed class EffectifTests : IDisposable
{
    private readonly ApplicationDeTest _app = Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task L_effectif_constate_compte_les_inscriptions_validees_meme_annulees_ensuite()
    {
        var classe = await _app.Rentree(LesEtoiles);
        var valide = await InscriptionDe("Afi", classe);
        var annule = await InscriptionDe("Rita", classe);
        await InscriptionDe("Yao", classe, valider: false);
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Directeur);
        (await _app.Envoyer(new AnnulerInscriptionCommand(annule.Inscription, "Départ de la famille"))).IsSuccess.ShouldBeTrue();

        _app.Utilisateur.DevientSysteme(LesEtoiles.Value);
        (await _app.Envoyer(new ConstaterEffectifCommand(new DateOnly(2026, 12, 1)))).IsSuccess.ShouldBeTrue();

        var constat = _app.Publicateur.De<V1.EffectifConstate>().ShouldHaveSingleItem();
        constat.Facturables.ShouldBe([valide.Eleve, annule.Eleve], ignoreOrder: true);
        constat.Transferes.ShouldBeEmpty();
    }

    [Fact]
    public async Task Rien_n_est_publie_hors_annee_scolaire()
    {
        await _app.Rentree(LesEtoiles);

        _app.Utilisateur.DevientSysteme(LesEtoiles.Value);
        (await _app.Envoyer(new ConstaterEffectifCommand(new DateOnly(2027, 8, 1)))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.EffectifConstate>().ShouldBeEmpty();
    }

    [Fact]
    public async Task La_capacite_ne_descend_pas_sous_l_effectif_et_une_classe_non_vide_reste_ouverte()
    {
        var classe = await _app.Rentree(LesEtoiles);
        await InscriptionDe("Afi", classe);
        await InscriptionDe("Rita", classe);

        (await _app.Envoyer(new ModifierCapaciteClasseCommand(classe, 1))).Error.ShouldBe(ClasseErrors.CapaciteInferieureAEffectif);
        (await _app.Envoyer(new ModifierCapaciteClasseCommand(classe, 2))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new FermerClasseCommand(classe))).Error.ShouldBe(ClasseErrors.ClasseNonVide);
    }

    private async Task<(Guid Eleve, Guid Inscription)> InscriptionDe(string prenoms, Guid classe, bool valider = true)
    {
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Secretaire);
        var eleve = (await _app.NouvelEleve(prenoms)).Id;
        var inscription = await _app.Inscrire(eleve, classe);
        if (valider)
        {
            _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Directeur);
            (await _app.Envoyer(new ValiderInscriptionCommand(inscription))).IsSuccess.ShouldBeTrue();
        }

        return (eleve, inscription);
    }
}
