using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;
using Scolarite.Domain.Mobilite;
using Scolarite.Tests.Domain.Builders;

namespace Scolarite.Tests.Domain.Eleves;

public sealed class EleveTests
{
    [Fact]
    public void Creer_un_eleve_leve_EleveCree_avec_son_identite_plateforme()
    {
        var identite = IdentiteEleveId.Nouveau();
        var matricule = Matricule.Generer(2026, 7);

        var eleve = Eleve.Creer(Ecoles.LesEtoiles, identite, matricule, EleveBuilder.EtatCivilParDefaut(), Temps.Au(2026, 9, 1)).Value;

        eleve.TenantId.ShouldBe(Ecoles.LesEtoiles.Value);
        eleve.IdentiteEleveId.ShouldBe(identite);
        eleve.Matricule.Value.ShouldBe("ELV-2026-00007");
        var evenement = eleve.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EleveCree>();
        evenement.IdentiteEleveId.ShouldBe(identite);
        evenement.Matricule.ShouldBe("ELV-2026-00007");
    }

    [Theory]
    [InlineData(2025, 1, 1)]
    [InlineData(1990, 1, 1)]
    public void Creer_un_eleve_hors_des_ages_admis_echoue(int annee, int mois, int jour)
    {
        var etatCivil = EleveBuilder.EtatCivilParDefaut(new DateOnly(annee, mois, jour));

        Eleve.Creer(Ecoles.LesEtoiles, IdentiteEleveId.Nouveau(), Matricule.Generer(2026, 1), etatCivil, Temps.Au(2026, 9, 1)).Error
            .ShouldBe(EleveErrors.AgeHorsLimites);
    }

    [Fact]
    public void Corriger_l_etat_civil_leve_EtatCivilCorrige()
    {
        var eleve = new EleveBuilder().Construire();
        var corrige = EtatCivil.Creer("Houngbédji", "Afiavi Rosine", Sexe.Feminin, new DateOnly(2014, 3, 12), "Porto-Novo").Value;

        eleve.CorrigerEtatCivil(corrige, Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        eleve.EtatCivil.ShouldBe(corrige);
        eleve.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<EtatCivilCorrige>();
    }

    [Fact]
    public void Corriger_avec_le_meme_etat_civil_ne_leve_rien()
    {
        var eleve = new EleveBuilder().Construire();

        eleve.CorrigerEtatCivil(EleveBuilder.EtatCivilParDefaut(), Temps.Au(2026, 10, 1)).IsSuccess.ShouldBeTrue();

        eleve.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Changer_la_photo_garde_la_reference_du_fichier()
    {
        var eleve = new EleveBuilder().Construire();

        eleve.ChangerPhoto(PhotoRef.Depuis("eleves/2026/afiavi.jpg").Value);

        eleve.Photo!.Cle.ShouldBe("eleves/2026/afiavi.jpg");
        eleve.RetirerPhoto();
        eleve.Photo.ShouldBeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("eleves/../secret.jpg")]
    [InlineData("eleves/une photo.jpg")]
    public void Une_reference_de_fichier_invalide_est_refusee(string cle)
    {
        PhotoRef.Depuis(cle).Error.ShouldBe(EleveErrors.ReferenceFichierInvalide);
    }

    [Fact]
    public void Ajouter_puis_retirer_une_piece_du_dossier()
    {
        var eleve = new EleveBuilder().Construire();

        var piece = eleve.AjouterPiece("Acte de naissance", "eleves/acte.pdf", Temps.Au(2026, 9, 2)).Value;

        eleve.Pieces.ShouldHaveSingleItem().Libelle.ShouldBe("Acte de naissance");
        eleve.RetirerPiece(piece).IsSuccess.ShouldBeTrue();
        eleve.Pieces.ShouldBeEmpty();
        eleve.RetirerPiece(piece).Error.ShouldBe(EleveErrors.PieceIntrouvable);
    }

    [Fact]
    public void Ajouter_une_piece_sans_libelle_echoue()
    {
        var eleve = new EleveBuilder().Construire();

        eleve.AjouterPiece(" ", "eleves/acte.pdf", Temps.Au(2026, 9, 2)).Error.ShouldBe(EleveErrors.LibellePieceInvalide);
    }

    [Fact]
    public void Ajouter_une_piece_au_dela_du_maximum_echoue()
    {
        var eleve = new EleveBuilder().Construire();
        for (var i = 0; i < Eleve.PiecesMaximum; i++)
        {
            eleve.AjouterPiece($"Pièce {i}", $"eleves/piece-{i}.pdf", Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        }

        eleve.AjouterPiece("Une de trop", "eleves/trop.pdf", Temps.Au(2026, 9, 2)).Error.ShouldBe(EleveErrors.TropDePieces);
    }

    [Fact]
    public void Le_premier_tuteur_rattache_devient_le_contact_principal()
    {
        var eleve = new EleveBuilder().Construire();
        var mere = TuteurId.Nouveau();

        eleve.RattacherTuteur(mere, LienFamilial.Mere, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        eleve.RattacherTuteur(TuteurId.Nouveau(), LienFamilial.Pere, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        eleve.ContactPrincipal!.Id.ShouldBe(mere);
        eleve.DomainEvents.OfType<TuteurRattache>().Count().ShouldBe(2);
    }

    [Fact]
    public void Rattacher_deux_fois_le_meme_tuteur_echoue()
    {
        var mere = TuteurId.Nouveau();
        var eleve = new EleveBuilder().AvecTuteur(mere, LienFamilial.Mere).Construire();

        eleve.RattacherTuteur(mere, LienFamilial.TuteurLegal, Temps.Au(2026, 9, 2)).Error.ShouldBe(EleveErrors.TuteurDejaRattache);
    }

    [Fact]
    public void Rattacher_un_cinquieme_tuteur_echoue()
    {
        var builder = new EleveBuilder();
        for (var i = 0; i < Eleve.TuteursMaximum; i++)
        {
            builder.AvecTuteur(TuteurId.Nouveau(), LienFamilial.Autre);
        }

        var eleve = builder.Construire();

        eleve.RattacherTuteur(TuteurId.Nouveau(), LienFamilial.Autre, Temps.Au(2026, 9, 2)).Error.ShouldBe(EleveErrors.TropDeTuteurs);
    }

    [Fact]
    public void Detacher_le_contact_principal_quand_il_reste_d_autres_tuteurs_echoue()
    {
        var mere = TuteurId.Nouveau();
        var eleve = new EleveBuilder().AvecTuteur(mere, LienFamilial.Mere).AvecTuteur(TuteurId.Nouveau(), LienFamilial.Pere).Construire();

        eleve.DetacherTuteur(mere, Temps.Au(2026, 9, 2)).Error.ShouldBe(EleveErrors.ContactPrincipalNonDetachable);
    }

    [Fact]
    public void Detacher_un_tuteur_apres_avoir_change_de_contact_principal_leve_TuteurDetache()
    {
        var mere = TuteurId.Nouveau();
        var pere = TuteurId.Nouveau();
        var eleve = new EleveBuilder().AvecTuteur(mere, LienFamilial.Mere).AvecTuteur(pere, LienFamilial.Pere).Construire();

        eleve.DesignerContactPrincipal(pere).IsSuccess.ShouldBeTrue();
        eleve.DetacherTuteur(mere, Temps.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();

        eleve.Tuteurs.ShouldHaveSingleItem().Id.ShouldBe(pere);
        eleve.ContactPrincipal!.Id.ShouldBe(pere);
        eleve.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<TuteurDetache>().TuteurId.ShouldBe(mere);
    }

    [Fact]
    public void Detacher_un_tuteur_non_rattache_echoue()
    {
        var eleve = new EleveBuilder().Construire();

        eleve.DetacherTuteur(TuteurId.Nouveau(), Temps.Au(2026, 9, 2)).Error.ShouldBe(EleveErrors.TuteurNonRattache);
    }
}
