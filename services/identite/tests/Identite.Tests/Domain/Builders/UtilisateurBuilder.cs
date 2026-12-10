using Identite.Domain.Comptes;

namespace Identite.Tests.Domain.Builders;

public static class UtilisateurBuilder
{
    public static readonly MotDePasseHache Hache = MotDePasseHache.Depuis(new string('a', 60)).Value;

    public static Utilisateur Parent()
    {
        var utilisateur = Utilisateur.CreerAvecTelephone(NomAffiche.Depuis("Koffi Houngbédji").Value, Telephone.Depuis("0197000001").Value, Temps.Au(2026, 9, 1));
        utilisateur.ClearDomainEvents();
        return utilisateur;
    }

    public static Utilisateur Personnel()
    {
        var utilisateur = Utilisateur.CreerAvecEmail(
            NomAffiche.Depuis("Awa Sossou").Value, Email.Depuis("awa@lesetoiles.bj").Value, Hache, null, Temps.Au(2026, 9, 1));
        utilisateur.ClearDomainEvents();
        return utilisateur;
    }
}
