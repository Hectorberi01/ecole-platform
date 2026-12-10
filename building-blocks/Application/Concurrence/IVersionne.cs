namespace BuildingBlocks.Application.Concurrence;

/// <summary>Représentation qui porte la version (xmin) de sa ressource : ETag en lecture.</summary>
public interface IVersionne
{
    uint Version { get; }
}
