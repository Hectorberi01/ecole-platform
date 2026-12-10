using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;
using Scolarite.Domain.Familles;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Tests.Domain.Builders;

/// <summary>Afiavi HOUNGBEDJI, née le 12/03/2014, aux Étoiles.</summary>
public sealed class EleveBuilder
{
    private static int _numero;
    private readonly List<(TuteurId Tuteur, LienFamilial Lien)> _tuteurs = [];
    private EcoleId _ecole = Ecoles.LesEtoiles;
    private DateOnly _naissance = new(2014, 3, 12);

    public static EtatCivil EtatCivilParDefaut(DateOnly? naissance = null) =>
        EtatCivil.Creer("Houngbédji", "Afiavi Rose", Sexe.Feminin, naissance ?? new DateOnly(2014, 3, 12), "Cotonou").Value;

    public EleveBuilder DeLEcole(EcoleId ecole)
    {
        _ecole = ecole;
        return this;
    }

    public EleveBuilder NeLe(DateOnly naissance)
    {
        _naissance = naissance;
        return this;
    }

    public EleveBuilder AvecTuteur(TuteurId tuteur, LienFamilial lien)
    {
        _tuteurs.Add((tuteur, lien));
        return this;
    }

    public Eleve Construire()
    {
        var temps = Temps.Au(2026, 9, 1);
        var matricule = Matricule.Generer(2026, Interlocked.Increment(ref _numero));
        var eleve = Eleve.Creer(_ecole, IdentiteEleveId.Nouveau(), matricule, EtatCivilParDefaut(_naissance), temps).Value;
        foreach (var (tuteur, lien) in _tuteurs)
        {
            eleve.RattacherTuteur(tuteur, lien, temps).IsSuccess.ShouldBeTrue();
        }

        eleve.ClearDomainEvents();
        return eleve;
    }
}
