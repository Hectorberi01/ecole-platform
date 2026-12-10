using Reporting.Application.Abstractions;

namespace Reporting.Tests.Application;

public sealed class ExcelDeTest : IGenerateurExcel
{
    public Task<byte[]> GenererAsync(string feuille, IReadOnlyList<string> colonnes, IReadOnlyList<IReadOnlyList<object?>> lignes, CancellationToken cancellationToken) =>
        Task.FromResult(new byte[] { (byte)lignes.Count });
}
