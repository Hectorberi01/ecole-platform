using BuildingBlocks.Application;

namespace Evaluation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddEvaluationApplication(this IServiceCollection services) =>
        services.AddMediator(typeof(AssemblyMarker).Assembly);
}
