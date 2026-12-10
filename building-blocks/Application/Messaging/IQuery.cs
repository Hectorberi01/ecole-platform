namespace BuildingBlocks.Application.Messaging;

#pragma warning disable CA1040 // Interface marqueur : porte le type de réponse.
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
#pragma warning restore CA1040
