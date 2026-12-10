using BuildingBlocks.Testing;
using Scolarite.Tests.Application.Fakes;

namespace Scolarite.Tests.Api;

public sealed class ScolariteApi() : ApiDeTest<AssemblyMarker>(ScolariteDeTest.Ports, ScolariteDeTest.Maintenant);
