using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Tests.Application.Fakes;

public sealed class BulletinsRecusEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<BulletinRecu, BulletinRecuId>(u), IBulletinRecuRepository;
