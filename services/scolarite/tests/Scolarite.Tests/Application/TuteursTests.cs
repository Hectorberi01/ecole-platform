using BuildingBlocks.Application.Behaviors;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Scolarite.Application;
using Scolarite.Application.Echanges;
using Scolarite.Application.Eleves.Commands.ChangerPhotoEleve;
using Scolarite.Application.Eleves.Commands.CorrigerEtatCivil;
using Scolarite.Application.Eleves.Commands.DesignerContactPrincipal;
using Scolarite.Application.Eleves.Commands.DetacherTuteur;
using Scolarite.Application.Eleves.Commands.ModifierTelephoneTuteur;
using Scolarite.Application.Eleves.Commands.RattacherTuteur;
using Scolarite.Application.Eleves.Commands.RetirerPhotoEleve;
using Scolarite.Application.Eleves.Queries.PhotoEleve;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;
using Scolarite.Tests.Application.Fakes;
using V1 = Scolarite.Contracts.V1;
using static Scolarite.Tests.Application.Fakes.ScolariteDeTest;

namespace Scolarite.Tests.Application;

public sealed class TuteursTests : IDisposable
{
    private readonly ApplicationDeTest _app = Creer();
    private readonly Guid _compte = Guid.CreateVersion7();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Un_nouveau_numero_detache_l_ancien_compte_et_rattache_le_numero_pour_chaque_enfant()
    {
        await _app.Rentree(LesEtoiles);
        var aine = await _app.NouvelEleve("Afi");
        var cadet = await _app.NouvelEleve("Kossi");
        var tuteur = await _app.Tuteur(aine.Id);
        await _app.Tuteur(cadet.Id);
        await _app.Recevoir(new Identite.Contracts.V1.CompteTuteurLie(tuteur, _compte, LesEtoiles.Value, Maintenant), LesEtoiles);
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Secretaire);

        (await _app.Envoyer(new ModifierTelephoneTuteurCommand(tuteur, "0196555555"))).IsSuccess.ShouldBeTrue();

        _app.Publicateur.De<V1.TuteurDetache>().Select(d => (d.EleveId, d.CompteId)).ShouldBe([(aine.Id, _compte), (cadet.Id, _compte)], ignoreOrder: true);
        _app.Publicateur.De<V1.TuteurRattache>().Where(r => r.Telephone.EndsWith("96555555", StringComparison.Ordinal)).Select(r => r.EleveId).ShouldBe([aine.Id, cadet.Id], ignoreOrder: true);
        _app.Service<TuteursEnMemoire>().Tous.Single().Utilisateur.ShouldBeNull();
    }

    [Fact]
    public async Task Le_numero_d_un_autre_tuteur_est_refuse()
    {
        await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        var tuteur = await _app.Tuteur(eleve.Id);
        await _app.Envoyer(new RattacherTuteurCommand(eleve.Id, "Houngbédji", "Awa", "0196000001", LienFamilialDto.Mere));

        (await _app.Envoyer(new ModifierTelephoneTuteurCommand(tuteur, "0196000001"))).Error.ShouldBe(TuteurErrors.TelephoneDejaUtilise);
    }

    [Fact]
    public async Task Detacher_un_tuteur_previent_identite_avec_son_compte()
    {
        await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        var pere = await _app.Tuteur(eleve.Id);
        await _app.Envoyer(new RattacherTuteurCommand(eleve.Id, "Houngbédji", "Awa", "0196000001", LienFamilialDto.Mere));
        await _app.Recevoir(new Identite.Contracts.V1.CompteTuteurLie(pere, _compte, LesEtoiles.Value, Maintenant), LesEtoiles);
        _app.Utilisateur.Devient(LesEtoiles.Value, Roles.Secretaire);

        // Le père, contact principal, part : la mère devient contact principal.
        (await _app.Envoyer(new DetacherTuteurCommand(eleve.Id, pere))).IsSuccess.ShouldBeTrue();
        var restant = _app.Service<ElevesEnMemoire>().Tous.Single().Tuteurs.ShouldHaveSingleItem();
        restant.EstContactPrincipal.ShouldBeTrue();

        var detache = _app.Publicateur.De<V1.TuteurDetache>().Last();
        (detache.EleveId, detache.TuteurId, detache.CompteId).ShouldBe((eleve.Id, pere, (Guid?)_compte));
    }

    [Fact]
    public async Task Le_contact_principal_change_de_tuteur()
    {
        await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        var pere = await _app.Tuteur(eleve.Id);
        var mere = (await _app.Envoyer(new RattacherTuteurCommand(eleve.Id, "Houngbédji", "Awa", "0196000001", LienFamilialDto.Mere))).Value;

        (await _app.Envoyer(new DesignerContactPrincipalCommand(eleve.Id, mere))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new DesignerContactPrincipalCommand(eleve.Id, Guid.CreateVersion7()))).Error.ShouldBe(EleveErrors.TuteurNonRattache);

        var tuteurs = _app.Service<ElevesEnMemoire>().Tous.Single().Tuteurs;
        tuteurs.Single(t => t.EstContactPrincipal).Id.Value.ShouldBe(mere);
        tuteurs.Single(t => t.Id.Value == pere).EstContactPrincipal.ShouldBeFalse();
    }

    [Fact]
    public async Task La_correction_d_etat_civil_est_publiee()
    {
        await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        var naissance = DateOnly.FromDateTime(Maintenant.UtcDateTime).AddYears(-9);

        (await _app.Envoyer(new CorrigerEtatCivilCommand(eleve.Id, "Houngbedji", "Afi Reine", SexeDto.Feminin, naissance, "Cotonou"))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new CorrigerEtatCivilCommand(eleve.Id, "Houngbedji", "Afi", SexeDto.Feminin, naissance.AddYears(8)))).Error.ShouldBe(EleveErrors.AgeHorsLimites);

        var corrige = _app.Publicateur.De<V1.EtatCivilCorrige>().ShouldHaveSingleItem();
        (corrige.EleveId, corrige.Prenoms).ShouldBe((eleve.Id, "Afi Reine"));
    }

    [Fact]
    public async Task La_photo_se_depose_se_lit_puis_se_retire()
    {
        await _app.Rentree(LesEtoiles);
        var eleve = await _app.NouvelEleve();
        byte[] image = [0x89, 0x50, 0x4E, 0x47];

        await Should.ThrowAsync<RequestValidationException>(() => _app.Envoyer(new ChangerPhotoEleveCommand(eleve.Id, new MemoryStream(image), "photo.gif")));
        (await _app.Envoyer(new ChangerPhotoEleveCommand(eleve.Id, new MemoryStream(image), "photo.png"))).IsSuccess.ShouldBeTrue();

        var lue = (await _app.Envoyer(new PhotoEleveQuery(eleve.Id))).Value;
        lue.TypeContenu.ShouldBe("image/png");
        lue.Contenu.ShouldBe(image);

        (await _app.Envoyer(new RetirerPhotoEleveCommand(eleve.Id))).IsSuccess.ShouldBeTrue();
        (await _app.Envoyer(new PhotoEleveQuery(eleve.Id))).Error.ShouldBe(ScolariteErrors.PhotoIntrouvable);
    }
}
