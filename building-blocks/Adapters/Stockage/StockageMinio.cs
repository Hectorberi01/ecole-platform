using BuildingBlocks.Application.Documents;
using BuildingBlocks.Tenancy;
using Minio;
using Minio.DataModel.Args;
using Minio.DataModel.ObjectLock;
using Minio.Exceptions;

namespace BuildingBlocks.Adapters.Stockage;

/// <summary>
/// Stockage objet MinIO (API S3). Les chemins de l'Application commencent par l'école ({dossier}/{ecole}/...) :
/// dans une requête d'école, un chemin d'une autre école est refusé à l'écriture et introuvable à la lecture.
/// </summary>
internal sealed class StockageMinio(IMinioClient client, OptionsStockage options, ITenantContext tenant) : IStockageFichiers
{
    private static readonly SemaphoreSlim Creation = new(1, 1);
    private static volatile bool _bucketPret;

    public async Task<string> EnregistrerAsync(string chemin, Stream contenu, string typeContenu, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contenu);
        if (!CheminValide(chemin) || !DeLEcoleCourante(chemin))
        {
            throw new InvalidOperationException($"Chemin de stockage refusé : {chemin}.");
        }

        await BucketAsync(cancellationToken);
        var flux = contenu.CanSeek ? contenu : await CopieAsync(contenu, cancellationToken);
        await client.PutObjectAsync(
            new PutObjectArgs().WithBucket(options.Bucket).WithObject(chemin).WithStreamData(flux).WithObjectSize(flux.Length - flux.Position).WithContentType(typeContenu),
            cancellationToken);
        return chemin;
    }

    public async Task<Stream?> OuvrirAsync(string cle, CancellationToken cancellationToken)
    {
        if (!CheminValide(cle) || !DeLEcoleCourante(cle))
        {
            return null;
        }

        await BucketAsync(cancellationToken);
        var copie = new MemoryStream();
        try
        {
            await client.GetObjectAsync(
                new GetObjectArgs().WithBucket(options.Bucket).WithObject(cle).WithCallbackStream((flux, ct) => flux.CopyToAsync(copie, ct)),
                cancellationToken);
        }
        catch (ObjectNotFoundException)
        {
            await copie.DisposeAsync();
            return null;
        }

        copie.Position = 0;
        return copie;
    }

    private bool DeLEcoleCourante(string chemin) =>
        tenant.TenantId is not { } ecole || chemin.Split('/').Contains(ecole.ToString(), StringComparer.OrdinalIgnoreCase);

    private static bool CheminValide(string chemin) =>
        !string.IsNullOrWhiteSpace(chemin) && !chemin.StartsWith('/') && !chemin.Split('/').Any(s => s is "" or "." or "..");

    private static async Task<Stream> CopieAsync(Stream contenu, CancellationToken cancellationToken)
    {
        var copie = new MemoryStream();
        await contenu.CopyToAsync(copie, cancellationToken);
        copie.Position = 0;
        return copie;
    }

    private async Task BucketAsync(CancellationToken cancellationToken)
    {
        if (_bucketPret)
        {
            return;
        }

        await Creation.WaitAsync(cancellationToken);
        try
        {
            if (!_bucketPret && !await client.BucketExistsAsync(new BucketExistsArgs().WithBucket(options.Bucket), cancellationToken))
            {
                var creation = new MakeBucketArgs().WithBucket(options.Bucket);
                if (options.VerrouillageAnnees > 0)
                {
                    creation = creation.WithObjectLock();
                }

                await client.MakeBucketAsync(creation, cancellationToken);
                if (options.VerrouillageAnnees > 0)
                {
                    var configuration = new ObjectLockConfiguration(ObjectRetentionMode.COMPLIANCE, options.VerrouillageAnnees * 365);
                    await client.SetObjectLockConfigurationAsync(
                        new SetObjectLockConfigurationArgs().WithBucket(options.Bucket).WithLockConfiguration(configuration), cancellationToken);
                }
            }

            _bucketPret = true;
        }
        finally
        {
            Creation.Release();
        }
    }
}
