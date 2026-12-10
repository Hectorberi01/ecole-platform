namespace BuildingBlocks.Application.Messaging;

#pragma warning disable CA1040 // Interface marqueur : porte le type de réponse.
/// <summary>Requête envoyée au médiateur et traitée par un seul handler.</summary>
public interface IRequest<out TResponse>
{
}
#pragma warning restore CA1040
