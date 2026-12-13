using Identite.Domain.Autorisations;
using Identite.Domain.Tenants;

namespace Identite.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static Role VersDomaine(this RoleUtilisateurDto valeur) =>
        valeur switch
        {
            RoleUtilisateurDto.Fondateur => Role.Fondateur,
            RoleUtilisateurDto.Directeur => Role.Directeur,
            RoleUtilisateurDto.Censeur => Role.Censeur,
            RoleUtilisateurDto.Secretaire => Role.Secretaire,
            RoleUtilisateurDto.Intendant => Role.Intendant,
            RoleUtilisateurDto.Comptable => Role.Comptable,
            RoleUtilisateurDto.Surveillant => Role.Surveillant,
            RoleUtilisateurDto.Enseignant => Role.Enseignant,
            RoleUtilisateurDto.Parent => Role.Parent,
            RoleUtilisateurDto.Eleve => Role.Eleve,
            RoleUtilisateurDto.AdministrateurPlateforme => Role.AdministrateurPlateforme,
            RoleUtilisateurDto.Caissier => Role.Caissier,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static RoleUtilisateurDto VersDto(this Role valeur) =>
        valeur switch
        {
            Role.Fondateur => RoleUtilisateurDto.Fondateur,
            Role.Directeur => RoleUtilisateurDto.Directeur,
            Role.Censeur => RoleUtilisateurDto.Censeur,
            Role.Secretaire => RoleUtilisateurDto.Secretaire,
            Role.Intendant => RoleUtilisateurDto.Intendant,
            Role.Comptable => RoleUtilisateurDto.Comptable,
            Role.Surveillant => RoleUtilisateurDto.Surveillant,
            Role.Enseignant => RoleUtilisateurDto.Enseignant,
            Role.Parent => RoleUtilisateurDto.Parent,
            Role.Eleve => RoleUtilisateurDto.Eleve,
            Role.AdministrateurPlateforme => RoleUtilisateurDto.AdministrateurPlateforme,
            Role.Caissier => RoleUtilisateurDto.Caissier,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypePeriode VersDomaine(this TypePeriodeDto valeur) =>
        valeur switch
        {
            TypePeriodeDto.Trimestre => TypePeriode.Trimestre,
            TypePeriodeDto.Semestre => TypePeriode.Semestre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypePeriodeDto VersDto(this TypePeriode valeur) =>
        valeur switch
        {
            TypePeriode.Trimestre => TypePeriodeDto.Trimestre,
            TypePeriode.Semestre => TypePeriodeDto.Semestre,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
