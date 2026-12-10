using BuildingBlocks.Domain;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Domain.Builders;

/// <summary>Classe de 6e A, 40 places, par défaut.</summary>
public sealed class ClasseBuilder
{
    private EcoleId _ecole = Ecoles.LesEtoiles;
    private AnneeScolaireId _annee = AnneeScolaireId.Nouveau();
    private Niveau _niveau = Niveau.Sixieme;
    private Serie? _serie;
    private int _capacite = 40;
    private bool _fermee;

    public ClasseBuilder DeLAnnee(AnneeScolaire annee)
    {
        _annee = annee.Id;
        _ecole = new EcoleId(annee.TenantId);
        return this;
    }

    public ClasseBuilder DeNiveau(Niveau niveau, Serie? serie = null)
    {
        _niveau = niveau;
        _serie = serie;
        return this;
    }

    public ClasseBuilder AvecCapacite(int capacite)
    {
        _capacite = capacite;
        return this;
    }

    public ClasseBuilder Fermee()
    {
        _fermee = true;
        return this;
    }

    public Classe Construire()
    {
        var temps = Temps.Au(2026, 9, 1);
        var classe = Classe.Creer(_ecole, _annee, _niveau, _serie, NomClasse.Depuis("6e A").Value, Capacite.Depuis(_capacite).Value, temps).Value;
        if (_fermee)
        {
            classe.Fermer(0, temps).IsSuccess.ShouldBeTrue();
        }

        classe.ClearDomainEvents();
        return classe;
    }
}
