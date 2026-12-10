using Scolarite.Domain.Eleves;
using Scolarite.Domain.Inscriptions;
using Scolarite.Domain.Referentiel;

namespace Scolarite.Tests.Domain.Builders;

/// <summary>Inscription demandée (frais non payés) par défaut.</summary>
public sealed class InscriptionBuilder
{
    private EleveId _eleve = EleveId.Nouveau();
    private AnneeScolaireId _annee = AnneeScolaireId.Nouveau();
    private ClasseId _classe = ClasseId.Nouveau();
    private TypeInscription _type = TypeInscription.Nouvelle;
    private StatutInscription _statut = StatutInscription.Demandee;

    public InscriptionBuilder Pour(Eleve eleve)
    {
        _eleve = eleve.Id;
        return this;
    }

    public InscriptionBuilder Dans(AnneeScolaire annee, Classe classe)
    {
        _annee = annee.Id;
        _classe = classe.Id;
        return this;
    }

    public InscriptionBuilder DansLAnnee(AnneeScolaireId annee)
    {
        _annee = annee;
        return this;
    }

    public InscriptionBuilder DeType(TypeInscription type)
    {
        _type = type;
        return this;
    }

    public InscriptionBuilder Validee()
    {
        _statut = StatutInscription.Validee;
        return this;
    }

    public InscriptionBuilder Transferee()
    {
        _statut = StatutInscription.Transferee;
        return this;
    }

    public InscriptionBuilder Annulee()
    {
        _statut = StatutInscription.Annulee;
        return this;
    }

    public Inscription Construire()
    {
        var inscription = Inscription.Demander(Ecoles.LesEtoiles, _eleve, _annee, _classe, _type, Temps.Au(2026, 9, 2)).Value;
        if (_statut is StatutInscription.Validee or StatutInscription.Transferee)
        {
            inscription.Valider(Temps.Au(2026, 9, 3)).IsSuccess.ShouldBeTrue();
        }

        if (_statut == StatutInscription.Transferee)
        {
            inscription.MarquerTransferee(Temps.Au(2027, 1, 10)).IsSuccess.ShouldBeTrue();
        }

        if (_statut == StatutInscription.Annulee)
        {
            inscription.Annuler("Désistement de la famille", Temps.Au(2026, 9, 5)).IsSuccess.ShouldBeTrue();
        }

        inscription.ClearDomainEvents();
        return inscription;
    }
}
