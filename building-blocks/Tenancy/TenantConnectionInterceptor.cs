using System.Data;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BuildingBlocks.Tenancy;

/// <summary>Positionne SESSION_CONTEXT(N'tenant_id') à chaque ouverture de connexion : base de la Row-Level Security SQL Server.</summary>
public sealed class TenantConnectionInterceptor(ITenantContext tenantContext) : DbConnectionInterceptor
{
    private const string Sql = "EXEC sp_set_session_context @key = N'tenant_id', @value = @tenant";

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        ArgumentNullException.ThrowIfNull(connection);
        using var command = CreateCommand(connection);
        command.ExecuteNonQuery();
    }

    public override async Task ConnectionOpenedAsync(DbConnection connection, ConnectionEndEventData eventData, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(connection);
        await using var command = CreateCommand(connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private DbCommand CreateCommand(DbConnection connection)
    {
        var command = connection.CreateCommand();
#pragma warning disable CA2100 // Requête constante, valeur passée en paramètre.
        command.CommandText = Sql;
#pragma warning restore CA2100
        var parameter = command.CreateParameter();
        parameter.ParameterName = "tenant";
        parameter.DbType = DbType.Guid;
        parameter.Value = tenantContext.TenantId is { } tenant ? tenant : DBNull.Value;
        command.Parameters.Add(parameter);
        return command;
    }
}
