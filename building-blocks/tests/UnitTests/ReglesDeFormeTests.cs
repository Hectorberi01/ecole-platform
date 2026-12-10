using BuildingBlocks.Application.Validation;
using FluentValidation;

namespace BuildingBlocks.UnitTests;

public sealed class ReglesDeFormeTests
{
    private sealed record Saisie(IReadOnlyList<Guid> Eleves);

    private sealed class SaisieValidator : AbstractValidator<Saisie>
    {
        public SaisieValidator() => RuleFor(s => s.Eleves).ListeSaisie(3).SansDoublon(e => e);
    }

    [Fact]
    public void Une_liste_saisie_est_non_vide_bornee_et_sans_doublon()
    {
        var validateur = new SaisieValidator();
        var eleve = Guid.CreateVersion7();

        validateur.Validate(new Saisie([eleve])).IsValid.ShouldBeTrue();
        validateur.Validate(new Saisie([])).IsValid.ShouldBeFalse();
        validateur.Validate(new Saisie([eleve, eleve])).IsValid.ShouldBeFalse();
        validateur.Validate(new Saisie([.. Enumerable.Range(0, 4).Select(_ => Guid.CreateVersion7())])).IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Une_piece_jointe_est_un_pdf_ou_une_image_de_5_mo_au_plus()
    {
        using var petite = new MemoryStream(new byte[1024]);
        using var grosse = new MemoryStream(new byte[ReglesDeForme.TaillePieceMaximale + 1]);

        ReglesDeForme.PieceAcceptable(null, null).ShouldBeTrue();
        ReglesDeForme.PieceAcceptable(petite, "certificat.PDF").ShouldBeTrue();
        ReglesDeForme.PieceAcceptable(petite, "page.html").ShouldBeFalse();
        ReglesDeForme.PieceAcceptable(petite, null).ShouldBeFalse();
        ReglesDeForme.PieceAcceptable(grosse, "scan.jpg").ShouldBeFalse();
    }
}
