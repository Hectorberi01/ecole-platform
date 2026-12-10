using Administratif.Domain.Cartes;
using Administratif.Tests.Domain.Builders;

namespace Administratif.Tests.Domain.Cartes;

public sealed class CarteEleveTests
{
    private static CarteEleve Emise() =>
        CarteEleve.Emettre(Ecoles.LesEtoiles, Guid.CreateVersion7(), Guid.CreateVersion7(), "eleves/afiavi.jpg", Horloge.Au(2026, 9, 15)).Value;

    [Fact]
    public void Emettre_une_carte_leve_CarteEleveEmise_en_version_1()
    {
        Emise().DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<CarteEleveEmise>().Version.ShouldBe(1);
    }

    [Fact]
    public void Une_carte_sans_photo_est_refusee()
    {
        CarteEleve.Emettre(Ecoles.LesEtoiles, Guid.CreateVersion7(), Guid.CreateVersion7(), " ", Horloge.Au(2026, 9, 15)).Error.ShouldBe(CartesErrors.PhotoManquante);
    }

    [Fact]
    public void Apres_une_reimpression_l_ancien_QR_ne_passe_plus()
    {
        var carte = Emise();
        var ancien = carte.Jeton.Valeur;

        carte.Reemettre("eleves/afiavi-2.jpg", Horloge.Au(2026, 11, 2)).IsSuccess.ShouldBeTrue();

        carte.Edition.Numero.ShouldBe(2);
        carte.EstValide(ancien).ShouldBeFalse();
        carte.EstValide(carte.Jeton.Valeur).ShouldBeTrue();
    }

    [Fact]
    public void Une_carte_revoquee_n_est_plus_valide_ni_reimprimable()
    {
        var carte = Emise();
        carte.Revoquer().IsSuccess.ShouldBeTrue();

        carte.EstValide(carte.Jeton.Valeur).ShouldBeFalse();
        carte.Reemettre("eleves/afiavi.jpg", Horloge.Au(2026, 11, 2)).Error.ShouldBe(CartesErrors.CarteRevoquee);
    }
}
