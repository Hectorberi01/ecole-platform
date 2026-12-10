using Communication.Domain.Modeles;
using Communication.Domain.Notifications;

namespace Communication.Tests.Domain.Builders;

public static class NotificationBuilder
{
    public static readonly Guid Parent = Guid.Parse("0193a5b0-7c1e-7a00-8000-0000000000aa");

    public static Destinataire ParentAvecAppEtTelephone => Destinataire.Depuis(Parent, true, "+2290197000001", null).Value;

    public static Notification Absence(Destinataire? destinataire = null) =>
        Notification.Creer(Ecoles.LesEtoiles, destinataire ?? ParentAvecAppEtTelephone, EvenementDeclencheur.AbsenceSignalee, "Afiavi est absente ce matin.", Temps.Au(2026, 10, 5)).Value;
}
