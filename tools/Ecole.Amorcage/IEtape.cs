namespace Ecole.Amorcage;

public interface IEtape
{
    string Nom { get; }

    Task ExecuterAsync(ContexteAmorcage contexte, CancellationToken ct);
}
