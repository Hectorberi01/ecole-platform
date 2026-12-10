namespace Scolarite.Domain.Eleves;

public static class LienFamilialExtensions
{
    /// <summary>Père, mère ou tuteur légal : sert à repérer les fratries.</summary>
    public static bool EstParental(this LienFamilial lien) => lien is LienFamilial.Pere or LienFamilial.Mere or LienFamilial.TuteurLegal;
}
