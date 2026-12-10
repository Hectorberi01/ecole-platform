using Scolarite.Domain.Familles;

namespace Scolarite.Tests.Domain.Familles;

public sealed class TelephoneTests
{
    [Theory]
    [InlineData("01 97 00 00 01", "+2290197000001")]
    [InlineData("97000001", "+2290197000001")]
    [InlineData("+229 01 97 00 00 01", "+2290197000001")]
    [InlineData("00229 0197000001", "+2290197000001")]
    [InlineData("+33 6 12 34 56 78", "+33612345678")]
    public void Un_numero_est_normalise_au_format_international(string saisie, string attendu)
    {
        Telephone.Depuis(saisie).Value.Numero.ShouldBe(attendu);
    }

    [Theory]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("+22901ABC00001")]
    [InlineData("0297000001")]
    public void Un_numero_invalide_est_refuse(string saisie)
    {
        Telephone.Depuis(saisie).Error.ShouldBe(TuteurErrors.TelephoneInvalide);
    }
}
