using BuildingBlocks.Persistence;
using BuildingBlocks.Persistence.Socle;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace BuildingBlocks.Adapters.Taches;

public static class TachesExtensions
{
    /// <summary>
    /// Tâches planifiées du service : Quartz en cluster sur la base du service (tables qrtz_), une instance active par déclenchement.
    /// Le schéma Quartz est créé par --migrer ; Taches:Actives=false n'enregistre ni l'ordonnanceur ni ses tâches.
    /// </summary>
    public static IServiceCollection AddEcoleTaches<TDbContext>(this IServiceCollection services, IConfiguration configuration, string service, string connectionName, Action<RegistreTaches> taches)
        where TDbContext : EcoleDbContext
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(taches);
        var options = new OptionsTaches();
        configuration.GetSection(OptionsTaches.Section).Bind(options);
        var registre = new RegistreTaches();
        taches(registre);

        services.AddSingleton(registre);
        services.AddSingleton<IExecuteurTaches, ExecuteurTaches<TDbContext>>();
        services.AddSingleton<IEtapeMigration, SchemaQuartz>();
        if (!options.Actives)
        {
            return services;
        }

        var fuseau = TimeZoneInfo.FindSystemTimeZoneById(options.Fuseau);
        var connexion = configuration.GetConnectionString(connectionName) ?? throw new InvalidOperationException($"ConnectionStrings:{connectionName} est obligatoire.");
        services.AddQuartz($"ecole-{service}", q =>
        {
            q.ConfigureScheduler(o =>
            {
                o.GenerateInstanceId = true;
                o.DefaultTimeZone = fuseau;
            });
            q.UsePersistentStore(store =>
            {
                store.UseSqlServer(source => source.ConnectionString = connexion);
                store.UseSystemTextJsonSerializer();
                store.UseClustering();
                store.ConfigureStore(o =>
                {
                    o.TablePrefix = SchemaQuartz.Prefixe;
                    o.SchemaProvisioning = SchemaProvisioning.Validate;
                });
            });

            foreach (var tache in registre.Taches)
            {
                var job = new JobKey(tache.Nom, service);
                q.AddJob<JobTache>(j => j.WithIdentity(job).StoreDurably(true).UsingJobData(JobTache.CleTache, tache.Nom));
                q.AddTrigger(t => t
                    .ForJob(job)
                    .WithIdentity(tache.Nom, service)
                    .WithCronSchedule(tache.Cron, c => c.InTimeZone(fuseau).WithMisfireInstruction(CronTriggerMisfireInstruction.FireAndProceed)));
            }
        });
        services.AddQuartzHostedService(o => o.WaitForJobsToComplete = true);
        return services;
    }
}
