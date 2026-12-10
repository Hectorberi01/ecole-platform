namespace BuildingBlocks.Application.Securite;

/// <summary>Requête portant sur un élève : un parent n'y accède que pour ses enfants, un élève que pour lui-même.</summary>
public interface IConcerneEleve
{
    Guid EleveId { get; }
}
