using Scolarite.Domain.Familles;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Familles;

public sealed class TuteurTests
{
    [Fact]
    public void Creer_un_tuteur_met_son_nom_en_majuscules()
    {
        var tuteur = Tuteur.Creer(Ecoles.LesEtoiles, " Houngbédji ", "Koffi", TuteurBuilder.Telephone("0197000001")).Value;

        tuteur.Nom.ShouldBe("HOUNGBÉDJI");
        tuteur.TenantId.ShouldBe(Ecoles.LesEtoiles.Value);
        tuteur.Telephone.Numero.ShouldBe("+2290197000001");
    }

    [Fact]
    public void Creer_un_tuteur_sans_nom_echoue()
    {
        Tuteur.Creer(Ecoles.LesEtoiles, " ", "Koffi", TuteurBuilder.Telephone("0197000001")).Error.ShouldBe(TuteurErrors.NomObligatoire);
    }

    [Fact]
    public void Un_contact_d_urgence_avec_le_numero_du_tuteur_est_refuse()
    {
        var tuteur = new TuteurBuilder().JoignableAu("0197000001").Construire();
        var contact = ContactUrgence.Depuis("Tante Rose", TuteurBuilder.Telephone("0197000001")).Value;

        tuteur.DefinirContactUrgence(contact).Error.ShouldBe(TuteurErrors.ContactUrgenceIdentique);
    }

    [Fact]
    public void Definir_un_contact_d_urgence_le_rattache_au_tuteur()
    {
        var tuteur = new TuteurBuilder().Construire();
        var contact = ContactUrgence.Depuis("Tante Rose", TuteurBuilder.Telephone("0196000002")).Value;

        tuteur.DefinirContactUrgence(contact).IsSuccess.ShouldBeTrue();

        tuteur.ContactUrgence.ShouldBe(contact);
    }

    [Fact]
    public void Prendre_le_numero_du_contact_d_urgence_comme_telephone_echoue()
    {
        var tuteur = new TuteurBuilder().Construire();
        tuteur.DefinirContactUrgence(ContactUrgence.Depuis("Tante Rose", TuteurBuilder.Telephone("0196000002")).Value).IsSuccess.ShouldBeTrue();

        tuteur.ChangerTelephone(TuteurBuilder.Telephone("0196000002"), Temps.Au(2026, 9, 2)).Error.ShouldBe(TuteurErrors.ContactUrgenceIdentique);
    }

    [Fact]
    public void Un_contact_d_urgence_sans_nom_est_refuse()
    {
        ContactUrgence.Depuis("", TuteurBuilder.Telephone("0196000002")).Error.ShouldBe(TuteurErrors.ContactUrgenceSansNom);
    }
}
