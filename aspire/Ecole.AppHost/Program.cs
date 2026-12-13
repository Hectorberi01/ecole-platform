var builder = DistributedApplication.CreateBuilder(args);

// Secrets de développement générés au premier lancement et conservés dans les user-secrets de l'AppHost.
var jwtDevKey = builder.AddParameter("jwt-dev-key", new GenerateParameterDefault { MinLength = 48, Special = false }, secret: true, persist: true);
var minioPassword = builder.AddParameter("minio-password", new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true, persist: true);

// SQL Server 2022 (image amd64, émulée sur Mac Apple Silicon). Les services s'y connectent en sa : la RLS ne les filtre pas en développement.
var sqlServer = builder.AddSqlServer("sqlserver")
    .WithEnvironment("MSSQL_MEMORY_LIMIT_MB", "2048")
    .WithDataVolume("ecole-sqlserver");
var kafka = builder.AddKafka("kafka").WithKafkaUI();
var redis = builder.AddRedis("redis");
// Silo : fork maintenu de MinIO, même API S3 (les images minio/minio ne sont plus publiées).
var minio = builder.AddContainer("minio", "docker.io/pgsty/silo", "RELEASE.2026-10-26T00-00-00Z")
    .WithArgs("server", "/data", "--console-address", ":9001")
    .WithEnvironment("MINIO_ROOT_USER", "ecole")
    .WithEnvironment("MINIO_ROOT_PASSWORD", minioPassword)
    .WithHttpEndpoint(targetPort: 9000, name: "api")
    .WithHttpEndpoint(targetPort: 9001, name: "console")
    .WithVolume("ecole-minio", "/data");

// Un service = une base SQL Server dédiée ({slug}_db), Kafka, Redis, MinIO (un bucket par service) et la clé JWT de développement.
// Ses migrations passent par un job dédié ({slug}-migration, argument --migrer) qui doit se terminer avant le démarrage.
IResourceBuilder<ProjectResource> Service<TProject>(string slug)
    where TProject : IProjectMetadata, new()
{
    var database = sqlServer.AddDatabase($"{slug}-db", $"{slug.Replace('-', '_')}_db");
    var migration = builder.AddProject<TProject>($"{slug}-migration")
        .WithArgs("--migrer")
        .WithReference(database).WaitFor(database);
    return builder.AddProject<TProject>(slug)
        .WithReference(database).WaitFor(database)
        .WaitForCompletion(migration)
        .WithReference(kafka).WaitFor(kafka)
        .WithReference(redis).WaitFor(redis)
        .WithEnvironment("Auth__DevSigningKey", jwtDevKey)
        .WithEnvironment("Stockage__Url", minio.GetEndpoint("api"))
        .WithEnvironment("Stockage__CleAcces", "ecole")
        .WithEnvironment("Stockage__CleSecrete", minioPassword)
        .WithHttpHealthCheck("/health/ready");
}

IResourceBuilder<ProjectResource>[] services =
[
    Service<Projects.Identite>("identite"),
    Service<Projects.Plateforme>("plateforme"),
    Service<Projects.Scolarite>("scolarite"),
    Service<Projects.Evaluation>("evaluation"),
    Service<Projects.VieScolaire>("vie-scolaire"),
    Service<Projects.Finance>("finance"),
    Service<Projects.Rh>("rh"),
    Service<Projects.Communication>("communication"),
    Service<Projects.Reporting>("reporting"),
    Service<Projects.Administratif>("administratif"),
];

// Fournisseurs externes simulés en développement (SMS, WhatsApp, push, e-mail, Mobile Money) : rien ne part.
IResourceBuilder<ProjectResource> Projet(string slug) => services.Single(s => s.Resource.Name == slug);
Projet("finance").WithEnvironment("MobileMoney__Mode", "Simulateur");
foreach (var canal in new[] { "Push", "Sms", "Email", "WhatsApp" })
{
    Projet("communication").WithEnvironment($"Communication__Fournisseurs__{canal}", "Simulateur");
}

// Scolarité confirme les codes OTP auprès d'Identité (découverte de service).
Projet("scolarite").WithReference(Projet("identite"));

var gateway = builder.AddProject<Projects.Ecole_Gateway>("gateway")
    .WithReference(redis)
    .WithEnvironment("Auth__DevSigningKey", jwtDevKey)
    .WithHttpHealthCheck("/health/ready")
    .WithExternalHttpEndpoints();
foreach (var service in services)
{
    gateway.WithReference(service).WaitFor(service);
}

// Lien imprimé dans le QR des documents : adresse publique de la passerelle.
services[^1].WithEnvironment("Administratif__UrlPublique", gateway.GetEndpoint("http"));

await builder.Build().RunAsync();
