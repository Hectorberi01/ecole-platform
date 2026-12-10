using BuildingBlocks.Application;

namespace Communication.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddCommunicationApplication(this IServiceCollection services) =>
        services.AddMediator(typeof(AssemblyMarker).Assembly)
            .AddScoped<Notifications.RemiseNotification>();
}
