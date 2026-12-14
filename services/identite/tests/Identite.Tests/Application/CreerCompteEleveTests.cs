using BuildingBlocks.Application.Securite;
using BuildingBlocks.Testing;
using Identite.Application.Comptes.Commands.CreerCompteEleve;
using Identite.Domain.Autorisations;
using Identite.Domain.Comptes;
using Identite.Tests.Application.Fakes;
using Identite.Tests.Domain.Builders;

namespace Identite.Tests.Application;

public sealed class CreerCompteEleveTests : IDisposable
{
    private readonly ApplicationDeTest _app = IdentiteDeTest.Creer();

    public void Dispose() => _app.Dispose();

    [Fact]
    public async Task La_secretaire_cree_le_compte_d_un_eleve_de_sa_classe()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Secretaire);
        var eleve = Guid.CreateVersion7();
        var classe = Guid.CreateVersion7();

        var resultat = await _app.Envoyer(new CreerCompteEleveCommand(eleve, classe, "Ulrich Tossou", "+229 01 66 00 00 01"));

        resultat.IsSuccess.ShouldBeTrue();
        var compte = _app.Service<UtilisateursEnMemoire>().Tous.ShouldHaveSingleItem();
        compte.Eleves.ShouldHaveSingleItem().Eleve.ShouldBe(eleve);
        compte.Attributions.ShouldHaveSingleItem().Portee.ShouldBe(Portee.DeLaClasse(Ecoles.LesEtoiles, classe));
    }

    [Fact]
    public async Task Le_telephone_d_un_parent_est_refuse()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        var parent = _app.AjouterParent();
        parent.RattacherEnfant(Ecoles.LesEtoiles, Guid.CreateVersion7(), _app.Horloge);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Directeur);

        var resultat = await _app.Envoyer(new CreerCompteEleveCommand(Guid.CreateVersion7(), Guid.CreateVersion7(), "Grâce Tossou", parent.Telephone!.Numero));

        resultat.Error.ShouldBe(ComptesErrors.CompteNonEleve);
    }

    [Fact]
    public async Task Un_enseignant_ne_cree_pas_de_compte_eleve()
    {
        _app.AjouterEcole(Ecoles.LesEtoiles);
        _app.Utilisateur.Devient(Ecoles.LesEtoiles.Value, Roles.Enseignant);

        await Should.ThrowAsync<AccesRefuseException>(() => _app.Envoyer(new CreerCompteEleveCommand(Guid.CreateVersion7(), Guid.CreateVersion7(), "Grâce Tossou", "+229 01 66 00 00 02")));
    }
}
