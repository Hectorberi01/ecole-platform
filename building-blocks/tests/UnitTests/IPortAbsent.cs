namespace BuildingBlocks.UnitTests;

public interface IPortAbsent
{
    Task<int> LireAsync(CancellationToken cancellationToken);
}
