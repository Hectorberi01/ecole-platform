using BuildingBlocks.Application.Documents;

namespace BuildingBlocks.UnitTests;

public sealed class Consommateur(IPortAbsent absent, IPortPresent present, IStockageFichiers stockage)
{
    public IPortAbsent Absent { get; } = absent;

    public IPortPresent Present { get; } = present;

    public IStockageFichiers Stockage { get; } = stockage;
}
