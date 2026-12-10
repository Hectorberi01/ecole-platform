using BuildingBlocks.Testing;
using Rh.Tests.Application.Fakes;

namespace Rh.Tests.Api;

public sealed class RhApi() : ApiDeTest<AssemblyMarker>(RhDeTest.Ports, RhDeTest.Maintenant);
