using BuildingBlocks.Application.Abstractions;

namespace BuildingBlocks.IntegrationTests;

public static class TestEvents
{
    public static readonly IntegrationEventDescriptor CoursCree = new("test.cours.v1", "test.cours-cree", 1);

    public static readonly IntegrationEventDescriptor Echec = new("test.echec.v1", "test.echec", 1);
}
