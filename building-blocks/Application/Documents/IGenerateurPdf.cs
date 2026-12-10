namespace BuildingBlocks.Application.Documents;

/// <summary>Rend un gabarit (bulletin, reçu, facture, certificat...) en PDF.</summary>
public interface IGenerateurPdf
{
    Task<byte[]> GenererAsync<TModele>(string gabarit, TModele modele, CancellationToken cancellationToken)
        where TModele : notnull;
}
