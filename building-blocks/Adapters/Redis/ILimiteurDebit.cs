namespace BuildingBlocks.Adapters.Redis;

/// <summary>Limitation de débit partagée entre les instances : au plus N appels par clé et par fenêtre.</summary>
public interface ILimiteurDebit
{
    Task<bool> AutoriserAsync(string cle, int limite, TimeSpan fenetre);
}
