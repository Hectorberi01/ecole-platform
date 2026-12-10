using Administratif.Application.Abstractions;

namespace Administratif.Tests.Application;

public sealed class DoubluresEleve : IDonneesEleve, ISignatureQr
{
    public Task<IReadOnlyDictionary<string, string>?> ChampsAsync(Guid eleve, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyDictionary<string, string>?>(new Dictionary<string, string> { ["Nom"] = "HOUNGBÉDJI", ["Prenoms"] = "Afi", ["Matricule"] = "2026-00001" });

    public string LienVerification(string jeton) => $"https://verifier.test/{jeton}";
}
