using BuildingBlocks.Testing;
using Administratif.Tests.Application;

namespace Administratif.Tests.Api;

public sealed class AdministratifApi() : ApiDeTest<AssemblyMarker>(AdministratifDeTest.Ports, AdministratifDeTest.Maintenant);
