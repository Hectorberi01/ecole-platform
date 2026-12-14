namespace Communication.Domain.Modeles;

/// <summary>Codes de connexion et de mot de passe : toujours envoyés (aucune désinscription), à la charge de la plateforme.</summary>
public static class EvenementsSecurite
{
    public static bool Concerne(EvenementDeclencheur evenement) =>
        evenement is EvenementDeclencheur.CodeOtp or EvenementDeclencheur.ReinitialisationMotDePasse;
}
