using BuildingBlocks.Domain;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Domain.Builders;

/// <summary>Année 2026-2027 découpée en trimestres, en préparation par défaut.</summary>
public sealed class AnneeScolaireBuilder
{
    public static readonly PlagePeriode[] Trimestres =
    [
        new(new DateOnly(2026, 9, 14), new DateOnly(2026, 12, 18)),
        new(new DateOnly(2027, 1, 4), new DateOnly(2027, 3, 26)),
        new(new DateOnly(2027, 4, 12), new DateOnly(2027, 7, 9)),
    ];

    private EcoleId _ecole = Ecoles.LesEtoiles;
    private bool _sansPeriodes;
    private bool _ouverte;
    private bool _cloturee;

    public AnneeScolaireBuilder DeLEcole(EcoleId ecole)
    {
        _ecole = ecole;
        return this;
    }

    public AnneeScolaireBuilder SansPeriodes()
    {
        _sansPeriodes = true;
        return this;
    }

    public AnneeScolaireBuilder Ouverte()
    {
        _ouverte = true;
        return this;
    }

    public AnneeScolaireBuilder Cloturee()
    {
        _ouverte = true;
        _cloturee = true;
        return this;
    }

    public AnneeScolaire Construire()
    {
        var annee = AnneeScolaire.Creer(_ecole, new DateOnly(2026, 9, 14), new DateOnly(2027, 7, 9)).Value;
        if (!_sansPeriodes)
        {
            annee.DecouperEnPeriodes(TypePeriode.Trimestre, Trimestres).IsSuccess.ShouldBeTrue();
        }

        if (_ouverte)
        {
            annee.Ouvrir(Temps.Au(2026, 9, 1)).IsSuccess.ShouldBeTrue();
        }

        if (_cloturee)
        {
            annee.Cloturer(Temps.Au(2027, 7, 10)).IsSuccess.ShouldBeTrue();
        }

        annee.ClearDomainEvents();
        return annee;
    }
}
