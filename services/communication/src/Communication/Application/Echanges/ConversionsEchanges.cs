using Communication.Domain.Annonces;
using Communication.Domain.Modeles;
using Communication.Domain.Notifications;

namespace Communication.Application.Echanges;

/// <summary>Traduction explicite entre les enums de l'API et ceux du domaine, valeur par valeur.</summary>
public static class ConversionsEchanges
{
    public static Canal VersDomaine(this CanalDto valeur) =>
        valeur switch
        {
            CanalDto.Push => Canal.Push,
            CanalDto.Sms => Canal.Sms,
            CanalDto.Email => Canal.Email,
            CanalDto.WhatsApp => Canal.WhatsApp,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static CanalDto VersDto(this Canal valeur) =>
        valeur switch
        {
            Canal.Push => CanalDto.Push,
            Canal.Sms => CanalDto.Sms,
            Canal.Email => CanalDto.Email,
            Canal.WhatsApp => CanalDto.WhatsApp,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static EvenementDeclencheur VersDomaine(this EvenementDeclencheurDto valeur) =>
        valeur switch
        {
            EvenementDeclencheurDto.CodeOtp => EvenementDeclencheur.CodeOtp,
            EvenementDeclencheurDto.EleveInscrit => EvenementDeclencheur.EleveInscrit,
            EvenementDeclencheurDto.AbsenceSignalee => EvenementDeclencheur.AbsenceSignalee,
            EvenementDeclencheurDto.RetardSignale => EvenementDeclencheur.RetardSignale,
            EvenementDeclencheurDto.NotesPubliees => EvenementDeclencheur.NotesPubliees,
            EvenementDeclencheurDto.BulletinPublie => EvenementDeclencheur.BulletinPublie,
            EvenementDeclencheurDto.PaiementRecu => EvenementDeclencheur.PaiementRecu,
            EvenementDeclencheurDto.EcheanceProche => EvenementDeclencheur.EcheanceProche,
            EvenementDeclencheurDto.EcheanceEnRetard => EvenementDeclencheur.EcheanceEnRetard,
            EvenementDeclencheurDto.EtapeTransfert => EvenementDeclencheur.EtapeTransfert,
            EvenementDeclencheurDto.AnnoncePubliee => EvenementDeclencheur.AnnoncePubliee,
            EvenementDeclencheurDto.RendezVousConfirme => EvenementDeclencheur.RendezVousConfirme,
            EvenementDeclencheurDto.SanctionPrononcee => EvenementDeclencheur.SanctionPrononcee,
            EvenementDeclencheurDto.PaiementEchoue => EvenementDeclencheur.PaiementEchoue,
            EvenementDeclencheurDto.CreditsSmsBas => EvenementDeclencheur.CreditsSmsBas,
            EvenementDeclencheurDto.FactureSaasEmise => EvenementDeclencheur.FactureSaasEmise,
            EvenementDeclencheurDto.FactureSaasEnRetard => EvenementDeclencheur.FactureSaasEnRetard,
            EvenementDeclencheurDto.BudgetDepasse => EvenementDeclencheur.BudgetDepasse,
            EvenementDeclencheurDto.AccesAssistanceAccorde => EvenementDeclencheur.AccesAssistanceAccorde,
            EvenementDeclencheurDto.ReinitialisationMotDePasse => EvenementDeclencheur.ReinitialisationMotDePasse,
            EvenementDeclencheurDto.RelanceImpaye => EvenementDeclencheur.RelanceImpaye,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static EvenementDeclencheurDto VersDto(this EvenementDeclencheur valeur) =>
        valeur switch
        {
            EvenementDeclencheur.CodeOtp => EvenementDeclencheurDto.CodeOtp,
            EvenementDeclencheur.EleveInscrit => EvenementDeclencheurDto.EleveInscrit,
            EvenementDeclencheur.AbsenceSignalee => EvenementDeclencheurDto.AbsenceSignalee,
            EvenementDeclencheur.RetardSignale => EvenementDeclencheurDto.RetardSignale,
            EvenementDeclencheur.NotesPubliees => EvenementDeclencheurDto.NotesPubliees,
            EvenementDeclencheur.BulletinPublie => EvenementDeclencheurDto.BulletinPublie,
            EvenementDeclencheur.PaiementRecu => EvenementDeclencheurDto.PaiementRecu,
            EvenementDeclencheur.EcheanceProche => EvenementDeclencheurDto.EcheanceProche,
            EvenementDeclencheur.EcheanceEnRetard => EvenementDeclencheurDto.EcheanceEnRetard,
            EvenementDeclencheur.EtapeTransfert => EvenementDeclencheurDto.EtapeTransfert,
            EvenementDeclencheur.AnnoncePubliee => EvenementDeclencheurDto.AnnoncePubliee,
            EvenementDeclencheur.RendezVousConfirme => EvenementDeclencheurDto.RendezVousConfirme,
            EvenementDeclencheur.SanctionPrononcee => EvenementDeclencheurDto.SanctionPrononcee,
            EvenementDeclencheur.PaiementEchoue => EvenementDeclencheurDto.PaiementEchoue,
            EvenementDeclencheur.CreditsSmsBas => EvenementDeclencheurDto.CreditsSmsBas,
            EvenementDeclencheur.FactureSaasEmise => EvenementDeclencheurDto.FactureSaasEmise,
            EvenementDeclencheur.FactureSaasEnRetard => EvenementDeclencheurDto.FactureSaasEnRetard,
            EvenementDeclencheur.BudgetDepasse => EvenementDeclencheurDto.BudgetDepasse,
            EvenementDeclencheur.AccesAssistanceAccorde => EvenementDeclencheurDto.AccesAssistanceAccorde,
            EvenementDeclencheur.ReinitialisationMotDePasse => EvenementDeclencheurDto.ReinitialisationMotDePasse,
            EvenementDeclencheur.RelanceImpaye => EvenementDeclencheurDto.RelanceImpaye,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static Langue VersDomaine(this LangueDto valeur) =>
        valeur switch
        {
            LangueDto.Francais => Langue.Francais,
            LangueDto.Anglais => Langue.Anglais,
            LangueDto.Fon => Langue.Fon,
            LangueDto.Yoruba => Langue.Yoruba,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static LangueDto VersDto(this Langue valeur) =>
        valeur switch
        {
            Langue.Francais => LangueDto.Francais,
            Langue.Anglais => LangueDto.Anglais,
            Langue.Fon => LangueDto.Fon,
            Langue.Yoruba => LangueDto.Yoruba,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeCible VersDomaine(this TypeCibleDto valeur) =>
        valeur switch
        {
            TypeCibleDto.Ecole => TypeCible.Ecole,
            TypeCibleDto.Classes => TypeCible.Classes,
            TypeCibleDto.Parents => TypeCible.Parents,
            TypeCibleDto.Personnel => TypeCible.Personnel,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };

    public static TypeCibleDto VersDto(this TypeCible valeur) =>
        valeur switch
        {
            TypeCible.Ecole => TypeCibleDto.Ecole,
            TypeCible.Classes => TypeCibleDto.Classes,
            TypeCible.Parents => TypeCibleDto.Parents,
            TypeCible.Personnel => TypeCibleDto.Personnel,
            _ => throw new ArgumentOutOfRangeException(nameof(valeur), valeur, null),
        };
}
