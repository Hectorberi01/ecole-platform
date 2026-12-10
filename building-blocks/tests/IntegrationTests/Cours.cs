using BuildingBlocks.Domain;

namespace BuildingBlocks.IntegrationTests;

public sealed class Cours : AggregateRoot<Guid>, ITenantOwned
{
    private Cours(Guid id, Guid tenantId, string nom)
        : base(id)
    {
        TenantId = tenantId;
        Nom = nom;
    }

    public Guid TenantId { get; private set; }

    public string Nom { get; private set; }

    public static Cours Creer(Guid tenantId, string nom)
    {
        var cours = new Cours(Guid.CreateVersion7(), tenantId, nom);
        cours.Raise(new CoursCree(cours.Id, nom, DateTimeOffset.UtcNow));
        return cours;
    }

    public void Renommer(string nom)
    {
        Nom = nom;
        Raise(new CoursRenomme(Id, nom, DateTimeOffset.UtcNow));
    }
}
