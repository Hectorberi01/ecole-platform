using BuildingBlocks.Domain;

namespace Plateforme.Domain.EcolesClientes;

/// <summary>Interlocuteur de HBA dans l'école (fondateur, directeur, comptable...).</summary>
public sealed class ContactEcole : Entity<ContactEcoleId>
{
    private ContactEcole(ContactEcoleId id, string nom, string fonction, string telephone)
        : base(id)
    {
        Nom = nom;
        Fonction = fonction;
        Telephone = telephone;
    }

    public string Nom { get; private set; }

    public string Fonction { get; private set; }

    public string Telephone { get; private set; }

    internal static ContactEcole? Creer(string nom, string fonction, string telephone)
    {
        var numero = new string((telephone ?? string.Empty).Where(c => char.IsAsciiDigit(c) || c == '+').ToArray());
        if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(fonction) || numero.Length < 8)
        {
            return null;
        }

        return new ContactEcole(ContactEcoleId.Nouveau(), nom.Trim(), fonction.Trim(), numero);
    }
}
