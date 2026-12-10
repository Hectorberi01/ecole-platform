using BuildingBlocks.Domain;
using Scolarite.Domain.Eleves;

namespace Scolarite.Domain.Mobilite;

/// <summary>Passage de l'élève dans une école : son dossier local (EleveId) et ses dates. Modifiée par IdentiteEleve.</summary>
public sealed class EcoleFrequentee : Entity<EcoleFrequenteeId>
{
    private EcoleFrequentee(EcoleFrequenteeId id, EcoleId ecole, EleveId eleve, DateOnly arrivee)
        : base(id)
    {
        Ecole = ecole;
        Eleve = eleve;
        Arrivee = arrivee;
    }

    public EcoleId Ecole { get; private set; }

    public EleveId Eleve { get; private set; }

    public DateOnly Arrivee { get; private set; }

    public DateOnly? Depart { get; private set; }

    public bool EstEnCours => Depart is null;

    internal static EcoleFrequentee Commencer(EcoleId ecole, EleveId eleve, DateOnly arrivee) => new(EcoleFrequenteeId.Nouveau(), ecole, eleve, arrivee);

    internal void Terminer(DateOnly depart) => Depart = depart;
}
