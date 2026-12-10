namespace BuildingBlocks.Domain.Results;

public interface IResultBase
{
    bool IsSuccess { get; }

    Error Error { get; }
}
