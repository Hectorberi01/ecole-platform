namespace Plateforme.Application.Echanges;

/// <summary>Valeurs de StatutEcoleCliente acceptées par l'API. Traduites vers le domaine par <see cref="ConversionsEchanges"/> : renommer une valeur du domaine ne change pas le contrat HTTP.</summary>
public enum StatutEcoleClienteDto
{
    Prospect,
    EnEssai,
    Active,
    Suspendue,
    Resiliee,
}
