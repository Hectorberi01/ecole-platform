using BuildingBlocks.Application.Abstractions;
using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Domain.Autorisations;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;
using Plateforme.Contracts.V1;
using Rh.Contracts.V1;
using Scolarite.Contracts.V1;
using V1 = Identite.Contracts.V1;

namespace Identite.Tests.Application;

public sealed class EvenementsEntrantsTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public EvenementsEntrantsTests() => _app.Utilisateur.DevientSysteme(Ecoles.LesEtoiles.Value);

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task Une_ecole_provisionnee_est_creee()
    {
        await Recevoir(new EcoleProvisionnee(Ecoles.LesEtoiles.Value, "Les Étoiles", "Cotonou", "BJ", IdentiteDeTest.Maintenant));

        _app.Service<EcolesEnMemoire>().Tous.ShouldHaveSingleItem().Nom.Valeur.ShouldBe("Les Étoiles");
    }

    [Fact]
    public async Task Une_ecole_provisionnee_dans_un_groupe_garde_son_groupe()
    {
        var groupe = Guid.CreateVersion7();

        await Recevoir(new EcoleProvisionnee(Ecoles.LesEtoiles.Value, "Les Étoiles", "Cotonou", "BJ", IdentiteDeTest.Maintenant, groupe));

        _app.Service<EcolesEnMemoire>().Tous.ShouldHaveSingleItem().Groupe!.Value.Value.ShouldBe(groupe);
    }

    [Fact]
    public async Task Un_tuteur_rattache_recoit_un_compte_parent_une_seule_fois()
    {
        await Recevoir(Tuteur(Guid.CreateVersion7()));
        await Recevoir(Tuteur(Guid.CreateVersion7()));

        var parent = _app.Service<UtilisateursEnMemoire>().Tous.ShouldHaveSingleItem();
        parent.Enfants.Count.ShouldBe(2);
        _app.Publicateur.De<V1.UtilisateurCree>().ShouldHaveSingleItem();
        _app.Publicateur.De<V1.RoleAttribue>().ShouldHaveSingleItem().Role.ShouldBe(Roles.Parent);
        _app.Publicateur.De<V1.CompteTuteurLie>().Select(l => l.UtilisateurId).Distinct().ShouldBe([parent.Id.Value]);
    }

    [Fact]
    public async Task Un_tuteur_detache_ne_suit_plus_l_eleve_et_le_nouveau_numero_recoit_son_compte()
    {
        var aine = Guid.CreateVersion7();
        var christelle = Guid.CreateVersion7();
        var tuteur = Tuteur(aine);
        await Recevoir(tuteur);
        await Recevoir(Tuteur(christelle));
        var parent = _app.Service<UtilisateursEnMemoire>().Tous.Single();

        var detache = new TuteurDetache(christelle, tuteur.TuteurId, IdentiteDeTest.Maintenant, parent.Id.Value);
        await Recevoir(detache);
        await Recevoir(detache);
        await Recevoir(tuteur with { EleveId = christelle, Telephone = "0196777777", NomTuteur = "Hermann Djossou" });

        parent.Enfants.Select(e => e.Eleve).ShouldBe([aine]);
        var nouveau = _app.Service<UtilisateursEnMemoire>().Tous.Single(u => u.Id != parent.Id);
        nouveau.Enfants.Select(e => e.Eleve).ShouldBe([christelle]);
    }

    [Fact]
    public async Task Un_numero_invalide_rejette_l_evenement()
    {
        await Should.ThrowAsync<EvenementRejeteException>(() => Recevoir(Tuteur(Guid.CreateVersion7()) with { Telephone = "12" }));
    }

    [Fact]
    public async Task Apres_le_transfert_le_parent_garde_l_ecole_d_origine_en_lecture_seule()
    {
        var eleve = Guid.CreateVersion7();
        await Recevoir(Tuteur(eleve));

        await Recevoir(new EleveTransfere(Guid.CreateVersion7(), Guid.CreateVersion7(), Ecoles.LesEtoiles.Value, eleve, IdentiteDeTest.Maintenant));

        var parent = _app.Service<UtilisateursEnMemoire>().Tous.Single();
        parent.RolesDansLEcole(Ecoles.LesEtoiles).Single().Etat.ShouldBe(EtatAttribution.LectureSeule);
    }

    [Theory]
    [InlineData("Enseignant", Role.Enseignant)]
    [InlineData("Intendance", Role.Intendant)]
    public async Task Le_personnel_embauche_recoit_le_role_de_son_poste(string poste, Role attendu)
    {
        var personnel = _app.AjouterPersonnel();
        var embauche = new PersonnelEmbauche(Guid.CreateVersion7(), personnel.Id.Value, poste, new DateOnly(2026, 9, 1));

        await Recevoir(embauche);
        await Recevoir(embauche);

        personnel.RolesDansLEcole(Ecoles.LesEtoiles).ShouldHaveSingleItem().Role.ShouldBe(attendu);
    }

    [Fact]
    public async Task Un_poste_sans_acces_ne_donne_aucun_role()
    {
        var personnel = _app.AjouterPersonnel();

        await Recevoir(new PersonnelEmbauche(Guid.CreateVersion7(), personnel.Id.Value, "Gardiennage", new DateOnly(2026, 9, 1)));

        personnel.Attributions.ShouldBeEmpty();
    }

    [Fact]
    public async Task Une_ecole_suspendue_par_la_plateforme_perd_ses_acces_puis_les_retrouve()
    {
        var ecole = _app.AjouterEcole(Ecoles.LesEtoiles);

        await Recevoir(new EcoleSuspendue(Ecoles.LesEtoiles.Value, IdentiteDeTest.Maintenant));
        await Recevoir(new EcoleResiliee(Ecoles.LesEtoiles.Value, IdentiteDeTest.Maintenant));

        ecole.Statut.ShouldBe(Identite.Domain.Tenants.StatutEcole.Suspendue);
        _app.Publicateur.De<V1.EcoleSuspendue>().ShouldHaveSingleItem();

        await Recevoir(new EcoleReactivee(Ecoles.LesEtoiles.Value, IdentiteDeTest.Maintenant));
        await Recevoir(new EcoleReactivee(Ecoles.LesEtoiles.Value, IdentiteDeTest.Maintenant));

        ecole.EstActive.ShouldBeTrue();
        _app.Publicateur.De<V1.EcoleReactivee>().ShouldHaveSingleItem();
    }

    [Fact]
    public async Task Le_personnel_sorti_perd_ses_roles_de_poste_et_garde_les_autres()
    {
        var personnel = _app.AjouterPersonnel();
        await Recevoir(new PersonnelEmbauche(Guid.CreateVersion7(), personnel.Id.Value, "Enseignant", new DateOnly(2026, 9, 1)));
        personnel.AttribuerRole(Role.Fondateur, Portee.DeLEcole(Ecoles.LesEtoiles), _app.Horloge).IsSuccess.ShouldBeTrue();
        var sortie = new PersonnelSorti(Guid.CreateVersion7(), new DateOnly(2027, 7, 31), personnel.Id.Value);

        await Recevoir(sortie);
        await Recevoir(sortie);

        personnel.RolesDansLEcole(Ecoles.LesEtoiles).ShouldHaveSingleItem().Role.ShouldBe(Role.Fondateur);
        _app.Publicateur.De<V1.RoleRetire>().ShouldHaveSingleItem().Role.ShouldBe(Roles.Enseignant);
    }

    [Fact]
    public async Task Une_sortie_sans_compte_lie_ne_change_rien()
    {
        await Recevoir(new PersonnelSorti(Guid.CreateVersion7(), new DateOnly(2027, 7, 31)));

        _app.Publicateur.De<V1.RoleRetire>().ShouldBeEmpty();
    }

    private static TuteurRattache Tuteur(Guid eleve) => new(eleve, Guid.CreateVersion7(), "Pere", "Koffi Houngbédji", "0197000001", IdentiteDeTest.Maintenant);

    /// <summary>Comme l'inbox : le handler puis l'enregistrement, dans la portée du message.</summary>
    private async Task Recevoir<T>(T evenement)
    {
        var contexte = new IntegrationEventContext(Guid.CreateVersion7(), typeof(T).Name, 1, DateTime.UtcNow, Ecoles.LesEtoiles.Value, "test", "correlation");
        await _app.Service<IIntegrationEventHandler<T>>().HandleAsync(evenement, contexte, CancellationToken.None);
        await _app.Service<IUnitOfWork>().SaveChangesAsync(CancellationToken.None);
    }
}
