using Rh.Domain.Personnel;

namespace Rh.Tests.Domain.Builders;

public static class EmployeBuilder
{
    public static Employe Enseignant(TypePoste poste = TypePoste.Enseignant)
    {
        var employe = Employe.Embaucher(Ecoles.LesEtoiles, "Dossou", "Rodrigue", Guid.CreateVersion7(), poste, new DateOnly(2026, 9, 1), Horloge.Au(2026, 9, 1)).Value;
        employe.ClearDomainEvents();
        return employe;
    }
}
