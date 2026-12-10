namespace Finance.Application.Encaissement.Commands.RapprocherMobileMoney;

public sealed record Rapprochement(int Concordants, int Confirmes, IReadOnlyList<string> Inconnus);
