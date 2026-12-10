namespace BuildingBlocks.Application.Messaging;

#pragma warning disable CA1040 // Interface marqueur : porte le type de réponse.
public interface ICommand<out TResponse> : IRequest<TResponse>, ICommandBase
{
}
#pragma warning restore CA1040
