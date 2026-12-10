namespace Ecole.Gateway.Tenancy;

/// <summary>École suspendue (impayé, fin d'essai, résiliation) : ses requêtes sont refusées.</summary>
public interface IEtatEcoles
{
    ValueTask<bool> EstSuspendueAsync(Guid ecole, CancellationToken cancellationToken);
}
