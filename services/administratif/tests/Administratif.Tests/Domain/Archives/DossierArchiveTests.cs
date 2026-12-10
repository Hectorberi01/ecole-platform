using Administratif.Domain.Archives;
using Administratif.Tests.Domain.Builders;

namespace Administratif.Tests.Domain.Archives;

public sealed class DossierArchiveTests
{
    [Fact]
    public void Archiver_un_element_leve_DossierArchiveMisAJour()
    {
        var dossier = DossierArchive.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), DureeConservation.DossierScolaire);

        dossier.Archiver(NatureElement.Bulletin, Guid.CreateVersion7(), "Bulletin T1 2026-2027", new DateOnly(2026, 12, 19), "bulletins/t1.pdf", Horloge.Au(2026, 12, 19)).IsSuccess.ShouldBeTrue();

        dossier.DomainEvents.ShouldHaveSingleItem().ShouldBeOfType<DossierArchiveMisAJour>().NombreElements.ShouldBe(1);
    }

    [Fact]
    public void Un_element_deja_archive_n_est_pas_ajoute_deux_fois()
    {
        var dossier = DossierArchive.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), DureeConservation.DossierScolaire);
        var bulletin = Guid.CreateVersion7();

        dossier.Archiver(NatureElement.Bulletin, bulletin, "Bulletin T1", new DateOnly(2026, 12, 19), null, Horloge.Au(2026, 12, 19)).IsSuccess.ShouldBeTrue();
        dossier.Archiver(NatureElement.Bulletin, bulletin, "Bulletin T1", new DateOnly(2026, 12, 19), null, Horloge.Au(2026, 12, 20)).IsSuccess.ShouldBeTrue();

        dossier.Elements.Count.ShouldBe(1);
    }

    [Fact]
    public void Le_dossier_est_purgeable_apres_la_duree_de_conservation_depuis_le_dernier_element()
    {
        var dossier = DossierArchive.Ouvrir(Ecoles.LesEtoiles, Guid.CreateVersion7(), DureeConservation.Depuis(10).Value);
        dossier.PurgeableLe.ShouldBeNull();

        dossier.Archiver(NatureElement.Inscription, Guid.CreateVersion7(), "Inscription 2026", new DateOnly(2026, 9, 2), null, Horloge.Au(2026, 9, 2)).IsSuccess.ShouldBeTrue();
        dossier.Archiver(NatureElement.Sortie, Guid.CreateVersion7(), "Sortie", new DateOnly(2027, 7, 9), null, Horloge.Au(2027, 7, 9)).IsSuccess.ShouldBeTrue();

        dossier.PurgeableLe.ShouldBe(new DateOnly(2037, 7, 9));
    }

    [Fact]
    public void Une_duree_de_conservation_nulle_est_refusee()
    {
        DureeConservation.Depuis(0).Error.ShouldBe(ArchivesErrors.DureeInvalide);
    }
}
