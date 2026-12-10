namespace Evaluation.Infrastructure.Persistence.Referentiel;

/// <summary>Origine d'un transfert : lue par l'école d'accueil, donc hors école.</summary>
internal sealed class DepartTransfert(Guid id, Guid ecoleOrigine, Guid eleveOrigine)
{
    public Guid Id { get; private set; } = id;

    public Guid EcoleOrigine { get; private set; } = ecoleOrigine;

    public Guid EleveOrigine { get; private set; } = eleveOrigine;
}
