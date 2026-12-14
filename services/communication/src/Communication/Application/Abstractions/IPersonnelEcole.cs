namespace Communication.Application.Abstractions;

/// <summary>Comptes du personnel de l'école courante (Identité), pour borner les destinataires d'un message.</summary>
public interface IPersonnelEcole
{
    Task<IReadOnlyCollection<Guid>> MembresAsync(CancellationToken cancellationToken);
}
