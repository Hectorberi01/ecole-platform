using Communication.Domain.Modeles;
using Communication.Domain.Notifications;
using Communication.Tests.Domain.Builders;

namespace Communication.Tests.Domain.Modeles;

public sealed class ModeleMessageTests
{
    private static ContenuModele Contenu(string texte) => ContenuModele.Depuis(texte).Value;

    [Fact]
    public void Rendre_un_modele_remplace_ses_variables()
    {
        var modele = ModeleMessage.Creer(Ecoles.LesEtoiles, EvenementDeclencheur.AbsenceSignalee, Langue.Francais, Contenu("{{eleve}} est absent(e) le {{date}}."));
        var variables = VariablesMessage.Depuis([new("eleve", "Afiavi"), new("date", "05/10")]).Value;

        modele.Rendre(variables).Value.ShouldBe("Afiavi est absent(e) le 05/10.");
    }

    [Fact]
    public void Rendre_sans_toutes_les_variables_echoue()
    {
        var contenu = Contenu("{{eleve}} est absent(e) le {{date}}.");

        contenu.Rendre(VariablesMessage.Depuis([new("eleve", "Afiavi")]).Value).Error.ShouldBe(ModelesErrors.VariableManquante("date"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Bonjour {{Eleve}}")]
    [InlineData("Bonjour {{eleve}")]
    public void Un_contenu_vide_ou_aux_variables_mal_ecrites_est_refuse(string texte)
    {
        ContenuModele.Depuis(texte).Error.ShouldBe(ModelesErrors.ContenuInvalide);
    }

    [Fact]
    public void Des_variables_en_double_sont_refusees()
    {
        VariablesMessage.Depuis([new("eleve", "A"), new("eleve", "B")]).Error.ShouldBe(NotificationsErrors.VariablesInvalides);
    }

    [Fact]
    public void Modifier_un_modele_incremente_la_version_et_leve_ModeleMessageModifie()
    {
        var modele = ModeleMessage.Creer(Ecoles.LesEtoiles, EvenementDeclencheur.PaiementRecu, Langue.Francais, Contenu("Paiement reçu."));

        modele.Modifier(Contenu("Paiement de {{montant}} reçu."), Temps.Au(2026, 9, 1));

        modele.Revision.ShouldBe(2);
        modele.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<ModeleMessageModifie>().Version.ShouldBe(2);
    }

    [Fact]
    public void Modifier_avec_le_meme_contenu_ne_change_rien()
    {
        var modele = ModeleMessage.Creer(Ecoles.LesEtoiles, EvenementDeclencheur.PaiementRecu, Langue.Francais, Contenu("Paiement reçu."));

        modele.Modifier(Contenu("Paiement reçu."), Temps.Au(2026, 9, 1));

        modele.Revision.ShouldBe(1);
        modele.DomainEvents.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(160, 'a', 1)]
    [InlineData(161, 'a', 2)]
    [InlineData(306, 'a', 2)]
    [InlineData(307, 'a', 3)]
    [InlineData(70, 'ê', 1)]
    [InlineData(71, 'ê', 2)]
    public void Les_segments_SMS_dependent_de_la_longueur_et_de_l_alphabet(int longueur, char caractere, int attendu)
    {
        NombreSegmentsSms.Pour(new string(caractere, longueur)).Valeur.ShouldBe(attendu);
    }

    [Fact]
    public void Les_accents_courants_du_francais_restent_en_GSM7()
    {
        NombreSegmentsSms.Pour("Élève absente à l'école, prévenue après l'appel.").Unicode.ShouldBeFalse();
    }

    [Fact]
    public void Un_caractere_etendu_compte_double()
    {
        NombreSegmentsSms.Pour(new string('€', 81)).Valeur.ShouldBe(2);
    }
}
