namespace BuildingBlocks.Application.Concurrence;

/// <summary>Représentation qui porte la version (rowversion) de sa ressource : ETag en lecture.</summary>
public interface IVersionne
{
    ulong Version { get; }
}
