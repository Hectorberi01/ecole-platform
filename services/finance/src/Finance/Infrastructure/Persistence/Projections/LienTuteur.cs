namespace Finance.Infrastructure.Persistence.Projections;

/// <summary>Lien élève-tuteur : les élèves qui partagent un tuteur forment une fratrie.</summary>
internal sealed class LienTuteur(Guid eleve, Guid tuteur)
{
    public Guid Eleve { get; private set; } = eleve;

    public Guid Tuteur { get; private set; } = tuteur;
}
