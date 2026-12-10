using BuildingBlocks.Testing;
using Communication.Tests.Application.Fakes;

namespace Communication.Tests.Api;

public sealed class CommunicationApi() : ApiDeTest<AssemblyMarker>(CommunicationDeTest.Ports, CommunicationDeTest.Maintenant);
