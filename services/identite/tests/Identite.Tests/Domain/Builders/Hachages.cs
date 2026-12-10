using Identite.Domain.Sessions;

namespace Identite.Tests.Domain.Builders;

public static class Hachages
{
    public static CodeOtpHache Code(char chiffre) => CodeOtpHache.Depuis(new string(chiffre, 64)).Value;

    public static RefreshTokenHache Jeton(char chiffre) => RefreshTokenHache.Depuis(new string(chiffre, 64)).Value;
}
