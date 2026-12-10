using Administratif.Application.Abstractions;
using Administratif.Domain.Documents;
using BuildingBlocks.Testing;

namespace Administratif.Tests.Application;

public sealed class DemandesDocumentEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DemandeDocument, DemandeDocumentId>(u), IDemandeDocumentRepository;
