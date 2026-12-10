using Plateforme.Domain.EcolesClientes;

namespace Plateforme.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static StatutEcoleCliente VersDomaine(this StatutEcoleClienteDto valeur) =>
        valeur switch
        {
            StatutEcoleClienteDto.Prospect => StatutEcoleCliente.Prospect,
            StatutEcoleClienteDto.EnEssai => StatutEcoleCliente.EnEssai,
            StatutEcoleClienteDto.Active => StatutEcoleCliente.Active,
            StatutEcoleClienteDto.Suspendue => StatutEcoleCliente.Suspendue,
            StatutEcoleClienteDto.Resiliee => StatutEcoleCliente.Resiliee,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static StatutEcoleClienteDto VersDto(this StatutEcoleCliente valeur) =>
        valeur switch
        {
            StatutEcoleCliente.Prospect => StatutEcoleClienteDto.Prospect,
            StatutEcoleCliente.EnEssai => StatutEcoleClienteDto.EnEssai,
            StatutEcoleCliente.Active => StatutEcoleClienteDto.Active,
            StatutEcoleCliente.Suspendue => StatutEcoleClienteDto.Suspendue,
            StatutEcoleCliente.Resiliee => StatutEcoleClienteDto.Resiliee,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
