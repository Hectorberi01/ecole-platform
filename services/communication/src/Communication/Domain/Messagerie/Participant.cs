using BuildingBlocks.Domain;

namespace Communication.Domain.Messagerie;

/// <summary>Personne de la conversation (identifiant Identite) ; LuJusquA marque sa lecture (nul : rien lu).</summary>
public sealed class Participant : Entity<Guid>
{
#pragma warning disable CS8618 // Propriétés renseignées par EF à la matérialisation.
    /// <summary>Réservé à EF Core (matérialisation).</summary>
    private Participant()
        : base(default!)
    {
    }
#pragma warning restore CS8618

    private Participant(Guid utilisateur, DateTimeOffset rejointLe)
        : base(utilisateur)
    {
        RejointLe = rejointLe;
    }

    public DateTimeOffset RejointLe { get; private set; }

    public DateTimeOffset? LuJusquA { get; private set; }

    internal static Participant Creer(Guid utilisateur, DateTimeOffset rejointLe) => new(utilisateur, rejointLe);

    internal void Lire(DateTimeOffset jusquA)
    {
        if (LuJusquA is null || jusquA > LuJusquA)
        {
            LuJusquA = jusquA;
        }
    }

    internal bool ALu(Message message) => LuJusquA is not null && message.EnvoyeLe <= LuJusquA;
}
