using BuildingBlocks.Domain.Results;

namespace Evaluation.Domain.BulletinsExternes;

public static class BulletinsExternesErrors
{
    public static readonly Error EcoleObligatoire = Error.Validation("bulletin-recu.ecole-obligatoire", "Le nom de l'école d'origine est obligatoire.");

    public static readonly Error PeriodeObligatoire = Error.Validation("bulletin-recu.periode-obligatoire", "La période du bulletin reçu est obligatoire.");

    public static readonly Error LigneInvalide = Error.Validation("bulletin-recu.ligne-invalide", "Chaque matière a un libellé et une moyenne de 0 à 20.");

    public static readonly Error SansSource = Error.Validation("bulletin-recu.sans-source", "Un bulletin hors plateforme est accompagné de son scan.");

    public static readonly Error AnneeEtClasseObligatoires = Error.Validation("bulletin-recu.annee-classe", "L'année scolaire et la classe sont obligatoires.");

    public static readonly Error RangInvalide = Error.Validation("bulletin-recu.rang", "Rang et effectif vont ensemble, avec un rang entre 1 et l'effectif.");

    public static readonly Error DejaEnregistre = Error.Conflict("bulletin-recu.deja-enregistre", "Un bulletin de cette période est déjà enregistré pour l'élève.");

    public static readonly Error RecuParTransfert = Error.Conflict("bulletin-recu.transfert", "Un bulletin reçu avec un transfert ne se retire pas.");
}
