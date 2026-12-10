using Scolarite.Domain.Familles;

namespace Scolarite.Tests.Domain.Builders;

public sealed class TuteurBuilder
{
    private string _telephone = "0197000001";

    public static Telephone Telephone(string numero) => Scolarite.Domain.Familles.Telephone.Depuis(numero).Value;

    public TuteurBuilder JoignableAu(string telephone)
    {
        _telephone = telephone;
        return this;
    }

    public Tuteur Construire() => Tuteur.Creer(Ecoles.LesEtoiles, "Houngbédji", "Koffi", Telephone(_telephone)).Value;
}
