using Communication.Domain.Annonces;
using Communication.Tests.Domain.Builders;

namespace Communication.Tests.Domain.Annonces;

public sealed class AnnoncesTests
{
    private static readonly Guid Parent = Guid.CreateVersion7();
    private static readonly Guid Censeur = Guid.CreateVersion7();

    private static CreneauRendezVous Creneau(int jour) =>
        CreneauRendezVous.Depuis(new DateTimeOffset(2026, 10, jour, 15, 0, 0, TimeSpan.Zero), TimeSpan.FromMinutes(30)).Value;

    [Fact]
    public void Publier_une_annonce_leve_AnnoncePubliee()
    {
        var annonce = Annonce.Rediger(Ecoles.LesEtoiles, Censeur, "Réunion de rentrée", "Samedi à 9 h.", CibleAnnonce.Depuis(TypeCible.Parents).Value).Value;

        annonce.Publier(Temps.Au(2026, 9, 10)).IsSuccess.ShouldBeTrue();

        annonce.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<AnnoncePubliee>().Cible.ShouldBe(TypeCible.Parents);
        annonce.Modifier("Autre", "Texte", CibleAnnonce.Depuis(TypeCible.Ecole).Value).Error.ShouldBe(AnnoncesErrors.DejaPubliee);
    }

    [Fact]
    public void Une_annonce_aux_classes_vise_au_moins_une_classe()
    {
        CibleAnnonce.Depuis(TypeCible.Classes).Error.ShouldBe(AnnoncesErrors.CibleInvalide);
        CibleAnnonce.Depuis(TypeCible.Ecole, [Guid.CreateVersion7()]).Error.ShouldBe(AnnoncesErrors.CibleInvalide);
    }

    [Fact]
    public void Confirmer_un_rendez_vous_leve_RendezVousConfirme()
    {
        var rendezVous = RendezVous.Demander(Ecoles.LesEtoiles, Parent, Censeur, null, "Notes du trimestre", Creneau(10), Temps.Au(2026, 10, 5)).Value;

        rendezVous.Confirmer(Temps.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();

        rendezVous.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<RendezVousConfirme>();
    }

    [Fact]
    public void Demander_un_rendez_vous_dans_le_passe_echoue()
    {
        RendezVous.Demander(Ecoles.LesEtoiles, Parent, Censeur, null, "Notes", Creneau(1), Temps.Au(2026, 10, 5)).Error.ShouldBe(AnnoncesErrors.CreneauPasse);
    }

    [Fact]
    public void Un_rendez_vous_refuse_ne_se_confirme_plus()
    {
        var rendezVous = RendezVous.Demander(Ecoles.LesEtoiles, Parent, Censeur, null, "Notes", Creneau(10), Temps.Au(2026, 10, 5)).Value;
        rendezVous.Refuser("Indisponible").IsSuccess.ShouldBeTrue();

        rendezVous.Confirmer(Temps.Au(2026, 10, 6)).Error.ShouldBe(AnnoncesErrors.TransitionInterdite(StatutRendezVous.Refuse, StatutRendezVous.Confirme));
    }

    [Fact]
    public void Un_rendez_vous_confirme_s_annule_avant_son_debut()
    {
        var rendezVous = RendezVous.Demander(Ecoles.LesEtoiles, Parent, Censeur, null, "Notes", Creneau(10), Temps.Au(2026, 10, 5)).Value;
        rendezVous.Confirmer(Temps.Au(2026, 10, 6)).IsSuccess.ShouldBeTrue();

        rendezVous.Annuler(Temps.Au(2026, 10, 9)).IsSuccess.ShouldBeTrue();

        rendezVous.Statut.ShouldBe(StatutRendezVous.Annule);
    }

    [Fact]
    public void Un_creneau_de_cinq_minutes_est_refuse()
    {
        CreneauRendezVous.Depuis(DateTimeOffset.UnixEpoch, TimeSpan.FromMinutes(5)).Error.ShouldBe(AnnoncesErrors.CreneauInvalide);
    }
}
