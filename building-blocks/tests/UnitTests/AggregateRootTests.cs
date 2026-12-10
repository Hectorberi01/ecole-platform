using BuildingBlocks.Domain;

namespace BuildingBlocks.UnitTests;

public sealed class AggregateRootTests
{
    [Fact]
    public void Collecte_puis_vide_les_evenements_de_domaine()
    {
        var aggregate = new Classe(Guid.CreateVersion7());

        aggregate.Ouvrir();

        aggregate.DomainEvents.Count.ShouldBe(1);
        aggregate.ClearDomainEvents();
        aggregate.DomainEvents.ShouldBeEmpty();
    }

    [Fact]
    public void Deux_entites_de_meme_identifiant_sont_egales()
    {
        var id = Guid.CreateVersion7();

        new Classe(id).ShouldBe(new Classe(id));
        new Classe(id).ShouldNotBe(new Classe(Guid.CreateVersion7()));
    }

    private sealed record ClasseOuverte(DateTimeOffset OccurredAt) : IDomainEvent;

    private sealed class Classe(Guid id) : AggregateRoot<Guid>(id)
    {
        public void Ouvrir() => Raise(new ClasseOuverte(DateTimeOffset.UtcNow));
    }
}
