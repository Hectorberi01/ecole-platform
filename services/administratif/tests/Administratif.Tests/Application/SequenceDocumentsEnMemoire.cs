using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;

namespace Administratif.Tests.Application;

public sealed class SequenceDocumentsEnMemoire : ISequenceDocuments
{
    private static int _sequence;

    public Task<int> ProchaineAsync(TypeDocument type, int annee, CancellationToken cancellationToken) => Task.FromResult(Interlocked.Increment(ref _sequence));
}
