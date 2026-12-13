using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

namespace BuildingBlocks.Testing;

/// <summary>SQL Server 2022 des tests (Testcontainers) : même image partout, mémoire bornée.</summary>
public static class SqlServerDeTest
{
    public const string Image = "mcr.microsoft.com/mssql/server:2022-latest";

    public static MsSqlContainer Creer() => new MsSqlBuilder(Image).WithEnvironment("MSSQL_MEMORY_LIMIT_MB", "1536").Build();

    /// <summary>Chaîne de connexion vers une base dédiée (créée par la migration), jamais master.</summary>
    public static string ChaineConnexion(MsSqlContainer conteneur, string baseDeDonnees)
    {
        ArgumentNullException.ThrowIfNull(conteneur);
        return new SqlConnectionStringBuilder(conteneur.GetConnectionString()) { InitialCatalog = baseDeDonnees }.ConnectionString;
    }
}
