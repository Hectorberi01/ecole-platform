using Scolarite.Application.Echanges;

namespace Scolarite.Api.Endpoints;

public sealed record TuteurRequete(string Nom, string Prenoms, string Telephone, LienFamilialDto Lien);
