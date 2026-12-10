using BuildingBlocks.Testing;
using Scolarite.Application.Abstractions;
using Scolarite.Domain.Mobilite;

namespace Scolarite.Tests.Application.Fakes;

public sealed class DemandesTransfertEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<DemandeTransfert, DemandeTransfertId>(u), IDemandeTransfertRepository;
