using Scolarite.Application.Abstractions;

namespace Scolarite.Tests.Application.Fakes;

/// <summary>Code OTP accepté : 123456.</summary>
public sealed class ConfirmationOtpDeTest : IConfirmationOtp
{
    public const string Code = "123456";

    public Task<bool> ConfirmerAsync(Guid utilisateurId, string code, CancellationToken cancellationToken) => Task.FromResult(code == Code);
}
