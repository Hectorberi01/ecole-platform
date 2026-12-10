namespace Ecole.Gateway.Tenancy;

/// <summary>Sans Redis (tests, outils locaux) : aucune école n'est vue suspendue.</summary>
internal sealed class ToutesEcolesActives : IEtatEcoles
{
    public ValueTask<bool> EstSuspendueAsync(Guid ecole, CancellationToken cancellationToken) => ValueTask.FromResult(false);
}
